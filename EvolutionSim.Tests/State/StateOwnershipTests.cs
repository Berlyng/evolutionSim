using EvolutionSim.Evolution;
using EvolutionSim.Models;

[Trait("Category", "Characterization")]
public class StateOwnershipTests
{
    [Fact]
    public void ConstructorAndLegacySettersKeepAliasesButViewDoesNotExposeLists()
    {
        var source = SimulationFactory.CreateDefault().State;
        var population = source.Population.Take(2).ToList();
        var census = source.DetectedSpecies.ToList();
        var state = new SimulationState(source.World, population, census);
        var view = state.AsReadOnly();
        var organisms = view.Population;
        var species = view.DetectedSpecies;

        Assert.Same(source.World, state.World);
        Assert.Same(population, state.Population);
        Assert.Same(census, state.DetectedSpecies);
        Assert.Same(view, state.AsReadOnly());
        Assert.False(organisms is IList<Organism> or System.Collections.IList);
        Assert.False(species is IList<SpeciesCluster> or System.Collections.IList);
        Assert.Same(population[0], organisms[0]);
        Assert.Same(census[0], species[0]);

        population.Reverse();
        Assert.Equal(population.AsEnumerable(), organisms);
        using var started = organisms.GetEnumerator();
        state.Population = [population[1]];
        state.DetectedSpecies = [];
        Assert.True(started.MoveNext());
        Assert.Same(population[0], started.Current);
        Assert.Same(population[1], Assert.Single(organisms));
        Assert.Empty(species);
        Assert.Same(organisms, view.Population);
        Assert.Same(species, view.DetectedSpecies);
        state.Population = population;
        state.DetectedSpecies = census;
        Assert.Same(population, state.Population);
        Assert.Same(census, state.DetectedSpecies);
        census.Clear();
        population.Clear();
        Assert.Empty(species);
        Assert.Empty(organisms);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BothRoutesReplaceSurvivorsAndRefreshCensusOnlyWhenDue(bool fast)
    {
        var engine = SimulationFactory.Create(SimulationConfig.Default with
        {
            RandomSeed = 42, InitialPopulation = 100, Cycles = 26, FastExperimentMode = fast
        });
        var state = engine.State;
        var view = state.AsReadOnly();
        var population = view.Population;
        var census = view.DetectedSpecies;
        int births = 0;
        for (int cycle = 1; cycle <= 26; cycle++)
        {
            var old = state.Population;
            var previous = state.DetectedSpecies;
            int initial = old.Count;
            var step = engine.Step()!;
            births += step.Births;
            Assert.Equal(initial + step.Births, old.Count);
            Assert.NotSame(old, state.Population);
            Assert.Equal(old.Where(o => o.IsAlive), population);
            Assert.Equal(state.Population.AsEnumerable(), population);
            Assert.Equal(cycle, view.CurrentCycle);
            Assert.Equal(cycle, state.World.Cycle);
            if (cycle == 25) Assert.NotSame(previous, state.DetectedSpecies);
            else Assert.Same(previous, state.DetectedSpecies);
            Assert.Equal(state.DetectedSpecies.AsEnumerable(), census);
        }
        Assert.True(births > 0);
        Assert.Null(engine.Step());
        Assert.Equal(26, view.CurrentCycle);
    }

    [Fact]
    public void EmptyAndSinglePopulationRespectTerminalRules()
    {
        var e = SimulationFactory.Create(SimulationConfig.Default with { InitialPopulation = 1 });
        var view = e.State.AsReadOnly();
        Assert.Single(view.Population);
        Assert.Contains(e.State.World.Regions, r => view.Population.All(o => o.RegionId != r.Id));
        Assert.True(e.CanStep);
        e.State.Population = [];
        Assert.False(e.CanStep);
        Assert.Null(e.Step());
        Assert.Equal(0, view.CurrentCycle);
    }

    [Fact]
    public void PauseManualStepAndLimitKeepExistingClockSemantics()
    {
        var c = new SimulationController(() => SimulationFactory.Create(SimulationConfig.Default with { Cycles = 2 }));
        var state = c.State;
        var view = state.AsReadOnly();
        c.Start();
        Assert.Equal(1, c.Tick()!.Cycle);
        c.Pause();
        Assert.Null(c.Tick());
        Assert.Equal(1, view.CurrentCycle);
        c.Resume();
        Assert.Equal(2, c.Step()!.Cycle);
        Assert.False(c.IsRunning);
        Assert.True(c.IsCompleted);
        Assert.Null(c.Step());
        state.AdvanceTo(2);
        Assert.Throws<InvalidOperationException>(() => state.AdvanceTo(1));
        Assert.Throws<InvalidOperationException>(() => state.AdvanceTo(3));
        Assert.Equal(2, view.CurrentCycle);
        Assert.Equal(2, state.World.Cycle);
    }
}
