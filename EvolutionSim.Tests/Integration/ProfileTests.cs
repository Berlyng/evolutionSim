using EvolutionSim.Models;

public class ProfileTests
{
    [Fact]
    public void CustomCouplingsDoNotEscapeStep()
    {
        var previous = PhenotypeEcologyContext.BodySizeCoupling;
        var e = SimulationFactory.Create(Reference.Config(42) with { BodySizeEcologicalCoupling = .25 });
        e.Step();
        Assert.Equal(previous, PhenotypeEcologyContext.BodySizeCoupling);
    }

    [Fact]
    public void FastModeOnlyReturnsFullRegionsAtTheLimit()
    {
        var e = SimulationFactory.Create(Reference.Config(42) with { Cycles = 2, FastExperimentMode = true });
        Assert.Empty(e.Step()!.Regions);
        Assert.Equal(3, e.Step()!.Regions.Count);
    }
}
