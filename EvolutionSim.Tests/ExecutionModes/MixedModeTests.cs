using System.Text.Json;
using Observe;

[Trait("Category", "Integration")]
public class MixedModeTests
{
    private static string Biology(Observer o) => JsonSerializer.Serialize(new
    {
        Population = o.PopulationHash(), Environment = o.EnvironmentState(),
        Common = o.Common(), History = o.HistoryState(), Census = o.Census(),
        o.Engine.CanStep
    });

    private static Observer Create(int seed, bool fast) =>
        new(Reference.Config(seed) with { InitialPopulation = 120, Cycles = 51, FastExperimentMode = fast });

    private static List<string> Isolated(int seed, bool fast)
    {
        var o = Create(seed, fast);
        var rows = new List<string> { Biology(o) };
        while (o.Engine.CanStep)
        {
            o.Advance();
            rows.Add(Biology(o));
        }
        return rows;
    }

    [Theory]
    [InlineData(42)]
    [InlineData(123)]
    public void InterleavingNormalAndFastPreservesEachIsolatedSequence(int fastSeed)
    {
        var normal = Isolated(42, false);
        var fast = Isolated(fastSeed, true);
        var a = Create(42, false);
        var b = Create(fastSeed, true);
        for (int cycle = 0; cycle <= 51; cycle++)
        {
            if (cycle != 0)
            {
                a.Advance();
                b.Advance();
                Assert.Equal(cycle % 25 == 0, b.Last!.SpeciesDetectionRan);
                Assert.NotEmpty(a.Last!.Regions);
                if (cycle < 51)
                {
                    Assert.Empty(b.Last.Regions);
                    Assert.Empty(b.Last.SpeciesHistory);
                    Assert.Empty(b.Text.Lines);
                    Assert.Null(b.Last.BoomBustDiagnostics);
                }
                else
                {
                    Assert.NotEmpty(b.Last.Regions);
                    Assert.NotEmpty(b.Last.SpeciesHistory);
                    Assert.NotNull(b.Last.BoomBustDiagnostics);
                }
            }
            Assert.Equal(normal[cycle], Biology(a));
            Assert.Equal(fast[cycle], Biology(b));
            if (fastSeed == 42) Assert.Equal(normal[cycle], fast[cycle]);
        }
        Assert.Null(b.Engine.Step());
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(false, 2)]
    [InlineData(true, 2)]
    public void GlobalExtinctionOnAndBetweenCensuses(bool fast, int interval)
    {
        var o = new Observer(Reference.Config(42) with
        {
            InitialPopulation = 10, Cycles = 3, FastExperimentMode = fast, SpeciesDetectionInterval = interval
        });
        var previous = o.State.DetectedSpecies;
        foreach (var organism in o.State.Population) organism.Die();
        o.Advance();
        Assert.True(o.Last!.IsExtinct);
        Assert.Equal(interval == 1, o.Last.SpeciesDetectionRan);
        Assert.Equal(interval != 1, ReferenceEquals(previous, o.State.DetectedSpecies));
        Assert.Single(o.History.GetEvents(), e => e.Type.ToString() == "SimulationExtinction");
        Assert.False(o.Engine.CanStep);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RegionalLossDoesNotStopSurvivingPopulation(bool fast)
    {
        var o = Create(42, fast);
        var away = o.State.World.Regions.First(r => r.Id != o.State.Population[0].RegionId);
        var migrant = o.State.Population.Last();
        migrant.MoveToLocation(away.Id, away.Patches.First().Id);
        migrant.Die();
        o.Advance();
        Assert.DoesNotContain(migrant, o.State.Population);
        Assert.True(o.Engine.CanStep);
        if (!fast)
            Assert.Equal(1, o.Last!.Regions.Single(r => r.RegionId == away.Id).Deaths);
        else Assert.Empty(o.Last!.Regions);
    }
}
