using EvolutionSim.Statistics;
using EvolutionSim.Simulation;

namespace EvolutionSim.Statistics.Projections;

internal static class PopulationStatisticsMapper
{
    internal static SimulationBoomBustDiagnosticsStepResult
        MapBoomBustDiagnostics(
            PopulationBoomBustDiagnostics diagnostics)
    {
        return new SimulationBoomBustDiagnosticsStepResult(
            Cycle:
                diagnostics.Cycle,

            Population:
                diagnostics.Population,

            Births:
                diagnostics.Births,

            Deaths:
                diagnostics.Deaths,

            NoBirthStreak:
                diagnostics.NoBirthStreak,

            TotalPlantBiomass:
                diagnostics.TotalPlantBiomass,

            TotalPlantCapacity:
                diagnostics.TotalPlantCapacity,

            TotalPlantCapacityFraction:
                diagnostics.TotalPlantCapacityFraction,

            TotalPlantBiomassPerCapita:
                diagnostics.TotalPlantBiomassPerCapita,

            ConsumptionToRegrowthRatio:
                diagnostics.ConsumptionToRegrowthRatio,

            RegionsWithSevereScarcity:
                diagnostics.RegionsWithSevereScarcity,

            RegionsWithOvershootSignal:
                diagnostics.RegionsWithOvershootSignal,

            Regions:
                diagnostics.Regions
                    .Select(
                        region =>
                            new SimulationBoomBustRegionStepResult(
                                RegionId:
                                    region.RegionId,

                                RegionName:
                                    region.RegionName,

                                Population:
                                    region.Population,

                                Births:
                                    region.Births,

                                Deaths:
                                    region.Deaths,

                                PlantCapacityFraction:
                                    region.PlantCapacityFraction,

                                PlantBiomassPerCapita:
                                    region.PlantBiomassPerCapita,

                                ConsumptionToRegrowthRatio:
                                    region.ConsumptionToRegrowthRatio,

                                NoBirthStreak:
                                    region.NoBirthStreak,

                                IsSeverelyResourceScarce:
                                    region.IsSeverelyResourceScarce,

                                HasOvershootSignal:
                                    region.HasOvershootSignal,

                                ScarcityEpisodeCount:
                                    region.ScarcityEpisodeCount,

                                IsScarcityRecoveryActive:
                                    region.IsScarcityRecoveryActive,

                                CurrentScarcityRecoveryDuration:
                                    region.CurrentScarcityRecoveryDuration,

                                LastScarcityRecoveryDuration:
                                    region.LastScarcityRecoveryDuration,

                                LongestScarcityRecoveryDuration:
                                    region.LongestScarcityRecoveryDuration
                            )
                    )
                    .ToList()
        );
    }
}
