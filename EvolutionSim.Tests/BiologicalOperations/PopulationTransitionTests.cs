using Observe;

[Trait("Category", "Characterization")]
public class PopulationTransitionTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FirstBroodMatchesCanonicalParentsAndInheritedTraits(bool fast)
    {
        var o = new Observer(SimulationConfig.Default with
        {
            RandomSeed = 42, Cycles = 24, FastExperimentMode = fast
        });
        for (int cycle = 1; cycle <= 6; cycle++)
        {
            o.Advance();
            Assert.Equal(0, o.Last!.Births);
        }
        o.Advance();
        Assert.Equal(2, o.Last!.Births);
        Assert.Equal(0, o.Last.Deaths);
        // Independent C7 trace from develop 7c87e4f, using PopulationHash v1.
        Assert.Equal("5790517BB7AE2E8B72F586BE846C35248B6CAEAEFC5E208050D6B4149D1FD28A",
            o.PopulationHash());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OffspringJoinAfterTheirParentsAndBeforeStableFiltering(bool fast)
    {
        // Deliberately exhaust both parents in this fixture only. Their deaths
        // occur after movement, so the second registration must account for them.
        var config = Reference.Config(42) with
        {
            InitialPopulation = 200, Cycles = 26, FastExperimentMode = fast,
            ReproductionCostPerParent = 10000
        };
        var o = new Observer(config);
        bool mixed = false;
        for (int t = 1; t <= 25; t++)
        {
            var old = o.State.Population;
            var initial = old.ToArray();
            var parents = initial.ToDictionary(x => x.Id);
            o.Advance();
            var result = o.Last!;
            var children = old.Skip(initial.Length).ToArray();
            var removed = old.Where(x => !x.IsAlive).ToArray();
            Assert.Equal(result.Births, children.Length);
            Assert.Equal(result.Deaths, removed.Length);
            Assert.Equal(initial, old.Take(initial.Length));
            Assert.NotSame(old, o.State.Population);
            Assert.Equal(old.Where(x => x.IsAlive), o.State.Population);
            Assert.Equal(children, o.State.Population.TakeLast(children.Length));
            Assert.Equal(initial.Length + result.Births - result.Deaths, result.Population);
            Assert.Equal(old.Count, old.Select(x => x.Id).Distinct().Count());
            foreach (var r in result.Regions)
            {
                Assert.Equal(children.Count(x => x.RegionId == r.RegionId), r.Births);
                Assert.Equal(removed.Count(x => x.RegionId == r.RegionId), r.Deaths);
            }
            var used = new HashSet<Guid>();
            foreach (var child in children)
            {
                Assert.Equal(0, child.Age);
                Assert.Equal(config.ChildInitialEnergy, child.Energy);
                Assert.True(child.IsAlive);
                Assert.NotNull(child.Genome);
                Assert.NotNull(child.Phenotype);
                foreach (var id in new[] { child.ParentAId, child.ParentBId })
                {
                    var parent = parents[id!.Value];
                    Assert.True(used.Add(parent.Id));
                    Assert.Equal(parent.Age, parent.LastReproductionAge);
                    Assert.False(parent.IsAlive);
                    Assert.Equal(parent.RegionId, child.RegionId);
                    Assert.Equal(parent.PatchId, child.PatchId);
                }
            }
            if (children.Length > 1 && removed.Length > 0)
            {
                mixed = true;
                Assert.True(result.CarcassBiomass > 0);
                break;
            }
        }
        Assert.True(mixed);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SingleFounderHasNoBirthsOrDeathsAtFirstStep(bool fast)
    {
        var e = SimulationFactory.Create(Reference.Config(42) with
        {
            InitialPopulation = 1, Cycles = 2, FastExperimentMode = fast
        });
        var founder = Assert.Single(e.State.Population);
        var r = e.Step()!;
        Assert.Equal(0, r.Births);
        Assert.Equal(0, r.Deaths);
        Assert.Equal(0, r.CarcassBiomass);
        Assert.Same(founder, Assert.Single(e.State.Population));
        Assert.Equal(1, founder.Age);
    }
}
