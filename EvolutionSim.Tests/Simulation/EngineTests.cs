public class EngineTests
{
    [Fact]
    public void StartsInValley()
    {
        var s = SimulationFactory.CreateDefault().State;
        Assert.Equal(0, s.CurrentCycle);
        Assert.Equal(1000, s.Population.Count);
        Assert.Single(s.DetectedSpecies);
        Assert.All(s.Population, o =>
        {
            Assert.Equal(0, o.RegionId);
            Assert.Equal(50, o.Energy);
            Assert.Null(o.ParentAId);
            Assert.InRange(o.PatchId, 0, 2);
        });
    }

    [Fact]
    public void ControllerStopsAtLimitAndResets()
    {
        var cfg = Reference.Config(42) with { Cycles = 2, InitialPopulation = 80 };
        var c = SimulationFactory.CreateController(cfg);
        var engine = SimulationFactory.Create(cfg);
        Assert.Null(c.Tick());
        c.Start();
        Assert.Equal(engine.Step()!.Population, c.Tick()!.Population);
        c.Pause();
        Assert.Null(c.Tick());
        var last = c.Step()!;
        Assert.Equal(2, last.Cycle);
        Assert.True(c.IsCompleted);
        Assert.False(c.IsRunning);
        Assert.Null(c.Engine.Step());
        Assert.Throws<InvalidOperationException>(() => c.State.AdvanceTo(0));
        c.Reset();
        Assert.Null(c.LastResult);
        Assert.Equal(0, c.State.CurrentCycle);
        Assert.Equal(engine.State.Population.Select(o => o.Energy), AfterTick(c));
    }

    private static double[] AfterTick(SimulationController c)
    {
        c.Step();
        return c.State.Population.Select(o => o.Energy).ToArray();
    }

    [Fact]
    public void ExtinctionIsTerminal()
    {
        var engine = SimulationFactory.Create(Reference.Config(42) with { InitialPopulation = 40 });
        foreach (var o in engine.State.Population) o.Die();
        var last = engine.Step()!;
        Assert.True(last.IsExtinct);
        Assert.Equal(40, last.Deaths);
        Assert.Empty(engine.State.Population);
        Assert.False(engine.CanStep);
        Assert.Null(engine.Step());
        Assert.Equal(1, engine.State.CurrentCycle);
    }
}
