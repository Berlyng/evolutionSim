using System.Text.Json;
using Observe;

[Trait("Category", "Integration")]
public class StateIsolationTests
{
    private static SimulationConfig Config(int seed) => SimulationConfig.Default with
    {
        RandomSeed = seed, InitialPopulation = 100, Cycles = 125
    };

    private static string Observation(Observer o) => JsonSerializer.Serialize(new
    {
        o.State.CurrentCycle, o.Engine.CanStep, Population = o.PopulationHash(),
        Environment = o.EnvironmentState(), Common = o.Common(),
        Census = o.Census(), History = o.HistoryState(),
        o.Last?.BoomBustDiagnostics, o.Text.Lines
    }, Options);

    private static readonly JsonSerializerOptions Options = new()
    {
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    private static List<string> Alone(int seed)
    {
        var o = new Observer(Config(seed));
        var states = new List<string> { Observation(o) };
        for (int i = 0; i < 100; i++)
        {
            o.Advance();
            states.Add(Observation(o));
        }
        return states;
    }

    [Theory]
    [InlineData(123)]
    [InlineData(42)]
    public void InterleavedMatchesEachIsolatedTrajectory(int secondSeed)
    {
        var first = Alone(42);
        var second = Alone(secondSeed);
        var a = new Observer(Config(42));
        var b = new Observer(Config(secondSeed));
        Assert.NotSame(a.State.World, b.State.World);
        Assert.NotSame(a.State.World.GetRegion(0), b.State.World.GetRegion(0));
        Assert.NotSame(a.State.Population[0], b.State.Population[0]);
        Assert.NotSame(a.History, b.History);
        for (int i = 0; i <= 100; i++)
        {
            if (i != 0)
            {
                a.Advance();
                b.Advance();
            }
            Assert.Equal(first[i], Observation(a));
            Assert.Equal(second[i], Observation(b));
            if (secondSeed == 42) Assert.Equal(first[i], second[i]);
        }
    }

    [Fact]
    public void CreatingAnotherWorldAtCycle100LeavesFirstWorldIntact()
    {
        var a = new Observer(Config(42));
        for (int i = 0; i < 100; i++) a.Advance();
        var before = Observation(a);
        var b = new Observer(Config(123));
        Assert.Equal(0, b.State.CurrentCycle);
        Assert.Equal(before, Observation(a));
    }

    [Fact]
    public void ResetReplacesOnlyTheOwningControllersWorld()
    {
        var a = new SimulationController(() => SimulationFactory.Create(Config(42)));
        var b = new Observer(Config(123));
        b.Advance();
        var before = Observation(b);
        a.Step();
        var old = a.State.AsReadOnly();
        a.Reset();
        Assert.Equal(1, old.CurrentCycle);
        Assert.Equal(0, a.State.AsReadOnly().CurrentCycle);
        Assert.NotSame(old, a.State.AsReadOnly());
        Assert.Null(a.LastResult);
        Assert.False(a.IsRunning);
        Assert.Equal(before, Observation(b));
    }

    [Fact]
    public void ExtinctionDoesNotStopOrPerturbAnotherWorld()
    {
        var a = new Observer(Config(42));
        var b = new Observer(Config(123));
        var reference = new Observer(Config(123));
        foreach (var organism in a.State.Population) organism.Die();
        a.Advance();
        Assert.False(a.Engine.CanStep);
        Assert.Null(a.Engine.Step());
        for (int i = 0; i < 25; i++)
        {
            b.Advance();
            reference.Advance();
            Assert.Equal(Observation(reference), Observation(b));
        }
    }
}
