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

    internal static List<PlantResourceRegionStatistics> ApplyEnergyCosts(
        SimulationState state, CarcassSystem carcassSystem, PlantResourceCycleTracker plants)
    {
        foreach (Organism organism in state.Population)
        {
            if (!organism.IsAlive) continue;

            Region region = state.World.GetRegion(organism.RegionId);
            Patch patch = state.World.GetPatch(organism.PatchId);
            organism.ConsumeEnergy(patch.GetLocalTemperature(region.Temperature));
        }

        // Medir antes de que los movimientos cambien la distribución regional.
        RegisterDeaths(state, carcassSystem);
        return plants.CalculateAfterFeeding(state.Population, state.World);
    }

    // Both scans are intentional. CarcassSystem deduplicates by organism ID
    // within a cycle, including kills already registered during feeding.
    internal static void RegisterDeaths(SimulationState state, CarcassSystem carcassSystem)
    {
        foreach (Organism organism in state.Population)
        {
            if (organism.IsAlive)
            {
                continue;
            }

            carcassSystem.RegisterDeath(organism);
        }
    }
}
