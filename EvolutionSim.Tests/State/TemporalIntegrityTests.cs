using System.Text.Json;
using Observe;

[Trait("Category", "Integration")]
public class TemporalIntegrityTests
{
    private static string Snapshot(Observer o) => JsonSerializer.Serialize(new
    {
        cycle = o.State.CurrentCycle,
        world = o.State.World.Cycle,
        population = o.PopulationHash(),
        environment = o.EnvironmentState(),
        common = o.Common(),
        census = o.Census(),
        history = o.HistoryState(),
        o.Engine.CanStep
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InvalidClockChangesLeaveTheWholeTrajectoryUntouched(bool fast)
    {
        var config = Reference.Config(42) with { InitialPopulation = 120, Cycles = 51, FastExperimentMode = fast };
        var subject = new Observer(config);
        var reference = new Observer(config);
        var state = subject.State;
        for (int cycle = 0; cycle <= config.Cycles; cycle++)
        {
            var expected = Snapshot(reference);
            Assert.Equal(cycle, state.CurrentCycle);
            Assert.Equal(cycle, state.World.Cycle);
            state.AdvanceTo(cycle);
            foreach (int invalid in new[] { -1, cycle - 1, cycle + 1, cycle + 3, int.MaxValue })
                Assert.Throws<InvalidOperationException>(() => state.AdvanceTo(invalid));
            Assert.Throws<InvalidOperationException>(() => state.World.AdvanceCycle());
            Assert.Equal(expected, Snapshot(subject));
            if (cycle == config.Cycles) break;
            subject.Advance();
            Assert.Equal(cycle, reference.State.World.Cycle);
            reference.Advance();
        }
        Assert.Null(subject.Engine.Step());
        Assert.Equal(Snapshot(reference), Snapshot(subject));
    }

    [Fact]
    public void ControllerKeepsBothClocksAcrossPauseExtinctionAndReset()
    {
        var c = SimulationFactory.CreateController(Reference.Config(123) with { Cycles = 5 });
        c.Start();
        Assert.Equal(1, c.Tick()!.Cycle);
        c.Pause();
        Assert.Null(c.Tick());
        Assert.Equal(1, c.State.World.Cycle);
        c.Resume();
        foreach (var organism in c.State.Population) organism.Die();
        Assert.True(c.Tick()!.IsExtinct);
        Assert.Equal(2, c.State.CurrentCycle);
        Assert.Equal(2, c.State.World.Cycle);
        Assert.Null(c.Step());
        c.Reset();
        Assert.Equal(0, c.State.CurrentCycle);
        Assert.Equal(0, c.State.World.Cycle);
        Assert.Equal(1, c.Step()!.Cycle);
        Assert.Equal(1, c.State.World.Cycle);
    }

    [Fact]
    public void StandaloneWorldRemainsIndependentUntilBoundToState()
    {
        var world = WorldFactory.CreateDefault();
        world.AdvanceCycle();
        var state = new SimulationState(world, [], []);
        Assert.Equal(1, state.CurrentCycle);
        Assert.Throws<InvalidOperationException>(() => world.AdvanceCycle());
        Assert.Equal(1, state.World.Cycle);
    }
}
