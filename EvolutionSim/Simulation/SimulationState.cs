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

    public int CurrentCycle
    {
        get;
        private set;
    }

    public SimulationState(
        Worldd world,
        List<Organism> population,
        List<SpeciesCluster> detectedSpecies)
    {
        World = world;
        _population = population;
        _detectedSpecies = detectedSpecies;
        CurrentCycle = 0;
    }

    public void AdvanceTo(
        int cycle)
    {
        if (cycle < CurrentCycle)
        {
            throw new InvalidOperationException(
                "Simulation cycle cannot move backwards."
            );
        }

        CurrentCycle = cycle;
    }
}
