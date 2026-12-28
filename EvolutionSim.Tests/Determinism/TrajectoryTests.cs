using EvolutionSim.Output;

public class TrajectoryTests
{
    private sealed class Counter : ISimulationOutput
    {
        public int Lines { get; private set; }
        public void WriteLine() => Lines++;
        public void WriteLine(string message) => Lines++;
    }

    private static string[] Trace(SimulationEngine engine)
    {
        var tracker = new Reference();
        List<string> trace = [];
        do
        {
            tracker.Observe(engine.State);
            if (engine.State.CurrentCycle % 5 == 0)
                trace.Add(tracker.Digest(engine.State));
        } while (engine.Step() != null);
        return trace.ToArray();
    }

    private static SimulationConfig Scenario(int seed = 42) =>
        Reference.Config(seed) with { InitialPopulation = 100, Cycles = 30 };

    [Fact]
    public void IndependentEnginesReplayTheSameTrajectory()
    {
        var a = SimulationFactory.Create(Scenario());
        var b = SimulationFactory.Create(Scenario());
        var expected = Trace(a);
        Assert.Equal(0, b.State.World.Cycle);
        Assert.All(b.State.Population, o => Assert.Equal(0, o.Age));
        Assert.Equal(expected, Trace(b));
    }

    [Fact]
    public void OtherSeedChangesFinalState() =>
        Assert.NotEqual(Trace(SimulationFactory.Create(Scenario()))[^1],
            Trace(SimulationFactory.Create(Scenario(123)))[^1]);

    [Fact]
    public void OutputAndFastTailPreserveBiology()
    {
        var output = new Counter();
        var expected = Trace(SimulationFactory.Create(Scenario()));
        Assert.Equal(expected, Trace(SimulationFactory.Create(Scenario(), output)));
        Assert.True(output.Lines > 0);
        Assert.Equal(expected, Trace(SimulationFactory.Create(Scenario() with { FastExperimentMode = true })));
    }
}
