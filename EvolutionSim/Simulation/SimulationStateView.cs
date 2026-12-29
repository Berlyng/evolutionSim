using System.Collections;
using EvolutionSim.Evolution;
using EvolutionSim.Models;

namespace EvolutionSim.Simulation;

/// <summary>
/// Live structural view of one state. Items remain shared, and a controller reset
/// creates a different state. Obtain a new view after resetting the controller.
/// </summary>
public sealed class SimulationStateView
{
    private readonly SimulationState _state;

    internal SimulationStateView(SimulationState state)
    {
        _state = state;
        Population = new LiveList<Organism>(state, static s => s.Population);
        DetectedSpecies = new LiveList<SpeciesCluster>(state, static s => s.DetectedSpecies);
    }

    public int CurrentCycle => _state.CurrentCycle;
    public IReadOnlyList<Organism> Population { get; }
    public IReadOnlyList<SpeciesCluster> DetectedSpecies { get; }

    // Resolve the current list on each new query. An enumerator stays bound to
    // the list it started on, including the usual List<T> mutation checks.
    private sealed class LiveList<T>(SimulationState state, Func<SimulationState, List<T>> select)
        : IReadOnlyList<T>
    {
        public int Count => select(state).Count;
        public T this[int index] => select(state)[index];
        public IEnumerator<T> GetEnumerator() => select(state).GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
