using EvolutionSim.Evolution;
using EvolutionSim.Simulation;

namespace EvolutionSim.Statistics.Projections;

internal static class CohortStatisticsMapper
{
    internal static SimulationMetabolicCohortStepResult MapCohort(
        MetabolicCohortDiagnostics cohort)
    {
        return new SimulationMetabolicCohortStepResult(
            Name:
                cohort.Name,
            Count:
                cohort.Count,
            Beneficial:
                cohort.Beneficial,
            Detrimental:
                cohort.Detrimental,
            Neutral:
                cohort.Neutral,
            AverageModifier:
                cohort.AverageModifier,
            AverageCostMultiplier:
                cohort.AverageCostMultiplier,
            P10Modifier:
                cohort.P10Modifier,
            P50Modifier:
                cohort.P50Modifier,
            P90Modifier:
                cohort.P90Modifier
        );
    }

    internal static SimulationThermalRegulationCohortStepResult
        MapThermalRegulationCohort(
            ThermalRegulationCohortDiagnostics cohort)
    {
        return new SimulationThermalRegulationCohortStepResult(
            Name:
                cohort.Name,

            Count:
                cohort.Count,

            Beneficial:
                cohort.Beneficial,

            Detrimental:
                cohort.Detrimental,

            Neutral:
                cohort.Neutral,

            AverageModifier:
                cohort.AverageModifier,

            AverageStressMultiplier:
                cohort.AverageStressMultiplier,

            AverageThermalFitness:
                cohort.AverageThermalFitness,

            AverageThermalStress:
                cohort.AverageThermalStress,

            P10Modifier:
                cohort.P10Modifier,

            P50Modifier:
                cohort.P50Modifier,

            P90Modifier:
                cohort.P90Modifier
        );
    }

    internal static SimulationBodySizeCohortStepResult
        MapBodySizeCohort(
            BodySizeCohortDiagnostics cohort)
    {
        return new SimulationBodySizeCohortStepResult(
            Name:
                cohort.Name,

            Count:
                cohort.Count,

            Beneficial:
                cohort.Beneficial,

            Detrimental:
                cohort.Detrimental,

            Neutral:
                cohort.Neutral,

            AverageModifier:
                cohort.AverageModifier,

            AverageEnergyCapacityMultiplier:
                cohort.AverageEnergyCapacityMultiplier,

            AverageGeneticSize:
                cohort.AverageGeneticSize,

            AverageBaseMaxEnergy:
                cohort.AverageBaseMaxEnergy,

            AverageMaxEnergy:
                cohort.AverageMaxEnergy,

            AverageCurrentEnergy:
                cohort.AverageCurrentEnergy,

            AverageEnergyFillFraction:
                cohort.AverageEnergyFillFraction,

            P10Modifier:
                cohort.P10Modifier,

            P50Modifier:
                cohort.P50Modifier,

            P90Modifier:
                cohort.P90Modifier
        );
    }

    internal static SimulationLocomotionCohortStepResult
        MapLocomotionCohort(
            LocomotionCohortDiagnostics cohort)
    {
        return new SimulationLocomotionCohortStepResult(
            Name:
                cohort.Name,

            Count:
                cohort.Count,

            Beneficial:
                cohort.Beneficial,

            Detrimental:
                cohort.Detrimental,

            Neutral:
                cohort.Neutral,

            AverageModifier:
                cohort.AverageModifier,

            AverageActivityCostMultiplier:
                cohort.AverageActivityCostMultiplier,

            AverageBaseActivityCost:
                cohort.AverageBaseActivityCost,

            AverageActivityCost:
                cohort.AverageActivityCost,

            AverageBasalMetabolicCost:
                cohort.AverageBasalMetabolicCost,

            AverageEnergyCost:
                cohort.AverageEnergyCost,

            P10Modifier:
                cohort.P10Modifier,

            P50Modifier:
                cohort.P50Modifier,

            P90Modifier:
                cohort.P90Modifier
        );
    }

    internal static SimulationFeedingSpecializationCohortStepResult
        MapFeedingSpecializationCohort(
            FeedingSpecializationCohortDiagnostics cohort)
    {
        return new SimulationFeedingSpecializationCohortStepResult(
            Name:
                cohort.Name,

            Count:
                cohort.Count,

            Beneficial:
                cohort.Beneficial,

            Detrimental:
                cohort.Detrimental,

            Neutral:
                cohort.Neutral,

            AverageModifier:
                cohort.AverageModifier,

            AveragePlantEnergyMultiplier:
                cohort.AveragePlantEnergyMultiplier,

            AveragePlantDigestionEfficiency:
                cohort.AveragePlantDigestionEfficiency,

            AverageEffectivePlantEnergyAssimilation:
                cohort.AverageEffectivePlantEnergyAssimilation,

            AverageFeedingCapacity:
                cohort.AverageFeedingCapacity,

            AverageCurrentEnergy:
                cohort.AverageCurrentEnergy,

            AverageEnergyFillFraction:
                cohort.AverageEnergyFillFraction,

            P10Modifier:
                cohort.P10Modifier,

            P50Modifier:
                cohort.P50Modifier,

            P90Modifier:
                cohort.P90Modifier
        );
    }
}
