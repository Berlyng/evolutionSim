using Observe;

[Trait("Category","Integration")]
public class TrajectoryComparisonTests
{
    [Fact]
    public void FirstChangeHasStableIdLocationAndMagnitude()
    {
        var a = new Observer(Reference.Config(42));
        var b = new Observer(Reference.Config(42));
        var founders = a.State.Population.Select(o => o.Id).ToList();
        for (int t=0;t<=3;t++)
        {
            if (t == 3) b.State.Population[7].SpendEnergy(.25);
            var diff = a.ComparePopulation(b,a.PopulationHash(),b.PopulationHash());
            if (t < 3)
            {
                Assert.Null(diff);
                a.Advance();
                b.Advance();
                continue;
            }
            Assert.NotNull(diff);
            Assert.Equal(3,diff.Cycle);
            Assert.Equal("$.Energy",diff.Metric);
            Assert.Equal(a.State.Population[7].RegionId,diff.Region);
            Assert.Equal(founders.IndexOf(a.State.Population[7].Id),diff.Organism);
            Assert.Equal(.25,diff.Magnitude!.Value,10);
        }
    }

    [Fact]
    public void LocalResourceChangeDoesNotRequirePopulationDifference()
    {
        var a = new Observer(Reference.Config(42));
        var b = new Observer(Reference.Config(42));
        b.State.World.GetPatch(0).Plants.Consume(1);
        Assert.Equal(a.PopulationHash(),b.PopulationHash());
        var change = Difference.Find(0,"Environment",a.EnvironmentState(),b.EnvironmentState());
        Assert.Equal("$.Regions[0].Patches[0].Biomass",change!.Metric);
        Assert.Equal(1,change.Magnitude);
    }

    [Theory]
    [InlineData(42)]
    [InlineData(98765)]
    public void ReadingHiddenHistoryDoesNotPerturbNextCensus(int seed)
    {
        var config = Reference.Config(seed) with { InitialPopulation = 120 };
        var a = new Observer(config);
        var b = new Observer(config);
        for (int t=1;t<=50;t++)
        {
            a.Advance();
            b.Advance();
            Assert.Null(Difference.Find(t,"Census",a.Census(),a.Census()));
            Assert.Null(Difference.Find(t,"History",a.HistoryState(),a.HistoryState()));
            Assert.Null(Difference.Find(t,"Environment",a.EnvironmentState(),a.EnvironmentState()));
        }
        Assert.Equal(b.PopulationHash(),a.PopulationHash());
        Assert.Null(Difference.Find(50,"History",b.HistoryState(),a.HistoryState()));
    }

    [Fact, Trait("KnownDefect","7")]
    public void TerminalDiagnosticOnlyCountsLastFastStep()
    {
        var cfg = Reference.Config(42) with { Cycles = 2 };
        var a = new Observer(cfg);
        var b = new Observer(cfg with { FastExperimentMode = true });
        for (int t=1;t<=2;t++)
        {
            a.Advance();
            b.Advance();
            Assert.Equal(a.PopulationHash(),b.PopulationHash());
            Assert.Null(Difference.Find(t,"Common",a.Common(),b.Common()));
        }
        Assert.Equal(2,a.Last!.BoomBustDiagnostics!.NoBirthStreak);
        Assert.Equal(1,b.Last!.BoomBustDiagnostics!.NoBirthStreak);
    }
}
