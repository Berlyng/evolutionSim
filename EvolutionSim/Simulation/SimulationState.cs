using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.World;

namespace EvolutionSim.Simulation;

public sealed class SimulationState
{
    public Worldd World { get; }

    private List<Organism> _population;
    private List<SpeciesCluster> _detectedSpecies;
    private SimulationStateView? _view;

    // Preserve the public List<T> contract and callers' original references.
    public List<Organism> Population
    {
        get => _population;
        set => ReplacePopulation(value);
    }

    public List<SpeciesCluster> DetectedSpecies
    {
        get => _detectedSpecies;
        set => ReplaceDetectedSpecies(value);
    }

    public SimulationStateView AsReadOnly() => _view ??= new SimulationStateView(this);

    internal void AddNewborns(List<Organism> newborns) => _population.AddRange(newborns);

    internal void ReplacePopulation(List<Organism> population) => _population = population;

    internal void ReplaceDetectedSpecies(List<SpeciesCluster> species) => _detectedSpecies = species;

    public int CurrentCycle => World.Cycle;

    public SimulationState(
        Worldd world,
        List<Organism> population,
        List<SpeciesCluster> detectedSpecies)
    {
        ArgumentNullException.ThrowIfNull(world);
        World = world;
        world.BindToSimulation();
        _population = population;
        _detectedSpecies = detectedSpecies;
    }

    /// <summary>Solo admite el ciclo actual. Para avanzar use SimulationEngine.Step.</summary>
    public void AdvanceTo(
        int cycle)
    {
        if (cycle != CurrentCycle)
        {
            throw new InvalidOperationException(
                "Use SimulationEngine.Step to advance the simulation."
            );
        }
    }
}
