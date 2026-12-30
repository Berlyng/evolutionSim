using EvolutionSim.Statistics;

public class TerminalTests
{
    [Fact]
    public void EmptyCollectorMarksMissingMeanWithZeroPopulation()
    {
        var snapshot = SimulationStatisticsCollector.Capture(0, [], 0, 0, WorldFactory.CreateDefault(), 0);
        Assert.Equal(0, snapshot.Population);
        Assert.Equal(0d, snapshot.AverageSpeed);
    }

    [Fact]
    public void OffIntervalExtinctionKeepsLastDetectionAndClosesHistory()
    {
        var e = SimulationFactory.CreateDefault();
        foreach (var o in e.State.Population) o.Die();
        var result = e.Step()!;
        Assert.True(result.IsExtinct);
        Assert.False(result.SpeciesDetectionRan);
        Assert.NotEmpty(e.State.DetectedSpecies);
        Assert.Contains(result.SpeciesHistoryEvents, x => x.Type == "SimulationExtinction");
    }
}
