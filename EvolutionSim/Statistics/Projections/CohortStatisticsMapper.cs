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
}
