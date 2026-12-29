using EvolutionSim.Ecology;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Output;
using EvolutionSim.Statistics;
using EvolutionSim.Statistics.Projections;
using EvolutionSim.World;

namespace EvolutionSim.Simulation;

internal static class StepStages
{
    internal static void AdvanceEnvironment(
        Worldd world, int cycle, ClimateSystem climate,
        PlantResourceCycleTracker plants, CarcassSystem carcasses)
    {
        climate.AdvanceCycle(world, cycle);
        plants.CaptureBeforeGrowth(world);
        world.AdvanceCycle();
        plants.CaptureAfterGrowth(world);
        carcasses.AdvanceCycle(world);
    }

    internal static FeedingResult Feed(SimulationState state, FeedingSystem feeding, double energyPerFoodUnit)
    {
        return feeding.Feed(state.Population, state.World, energyPerFoodUnit);
    }
}
