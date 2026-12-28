using Observe;

[Trait("Category","Characterization")]
public class ResultTests
{
    [Fact]
    public void DetectionAndMorphologyCoincideAtCensusOnly()
    {
        var o = new Observer(Reference.Config(123) with { InitialPopulation = 120 });
        for (int t=1; t<=26; t++)
        {
            o.Advance();
            var r = o.Last!;
            Assert.Equal(t,r.Cycle);
            Assert.Equal(t == 25,r.SpeciesDetectionRan);
            Assert.Equal(t == 25,r.MorphologyDivergence != null);
            Assert.Equal(t < 25 ? 1 : 2,r.SpeciesHistory.Single().DetectionCount);
            Assert.Equal(r.Population,r.GenomeStructure.LivingPopulation);
            Assert.Equal(r.Births,r.Regions.Sum(x => x.Births));
            Assert.Equal(r.Deaths,r.Regions.Sum(x => x.Deaths));
            Assert.Equal(r.Population,r.BoomBustDiagnostics!.Population);
        }
    }

    [Fact, Trait("KnownDefect","3")]
    public void TerminalFastTailHidesExtinctionEventFromDto()
    {
        var o = new Observer(Reference.Config(42) with { FastExperimentMode = true });
        foreach (var item in o.State.Population) item.Die();
        o.Advance();
        Assert.True(o.Last!.IsExtinct);
        Assert.Empty(o.Last.SpeciesHistoryEvents);
        Assert.Contains(o.History.GetEvents(),e => e.Type.ToString() == "SimulationExtinction");
        Assert.False(o.Engine.CanStep);
    }
}
