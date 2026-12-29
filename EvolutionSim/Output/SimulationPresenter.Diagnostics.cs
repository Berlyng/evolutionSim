using EvolutionSim.Ecology;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Simulation;
using EvolutionSim.Statistics;
using EvolutionSim.World;

namespace EvolutionSim.Output;

internal sealed partial class SimulationPresenter
{
    internal void Write(PopulationBoomBustDiagnostics boomBustDiagnostics)
    {
        output.WriteLine(
            $"   Boom/Bust | " +
            $"PlantCap: {boomBustDiagnostics.TotalPlantCapacityFraction:P1} | " +
            $"Bio/ind: {boomBustDiagnostics.TotalPlantBiomassPerCapita:F2} | " +
            $"Cons/Regen: {boomBustDiagnostics.ConsumptionToRegrowthRatio:F2} | " +
            $"SinNac: {boomBustDiagnostics.NoBirthStreak} | " +
            $"Escasez severa: {boomBustDiagnostics.RegionsWithSevereScarcity} | " +
            $"Overshoot: {boomBustDiagnostics.RegionsWithOvershootSignal}"
        );

        foreach (
            PopulationBoomBustRegionDiagnostics boomBustRegion
            in boomBustDiagnostics.Regions
                .Where(
                    region =>
                        region.NoBirthStreak >= 5
                        ||
                        region.IsSeverelyResourceScarce
                        ||
                        region.HasOvershootSignal
                        ||
                        region.IsScarcityRecoveryActive
                )
        )
        {
            output.WriteLine(
                $"      {boomBustRegion.RegionName,-18} | " +
                $"Cap: {boomBustRegion.PlantCapacityFraction:P1} | " +
                $"Bio/ind: {boomBustRegion.PlantBiomassPerCapita:F2} | " +
                $"Cons/Regen: {boomBustRegion.ConsumptionToRegrowthRatio:F2} | " +
                $"SinNac: {boomBustRegion.NoBirthStreak} | " +
                $"ScarcityRun: {boomBustRegion.CurrentScarcityRecoveryDuration} | " +
                $"Episodes: {boomBustRegion.ScarcityEpisodeCount}"
            );
        }
    }

    internal void Write(MetabolicEfficiencyEffectStatistics metabolicEfficiencyEffectStatistics)
    {
        output.WriteLine(
            $"   Efecto metabolico activo | " +
            $"ModAvg: {metabolicEfficiencyEffectStatistics.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"CostMultAvg: {metabolicEfficiencyEffectStatistics.AverageCostMultiplier:F4} | " +
            $"Benef: {metabolicEfficiencyEffectStatistics.BeneficialOrganisms} | " +
            $"Perjud: {metabolicEfficiencyEffectStatistics.DetrimentalOrganisms} | " +
            $"Neutros: {metabolicEfficiencyEffectStatistics.NeutralOrganisms} | " +
            $"RangoMult: {metabolicEfficiencyEffectStatistics.MinimumCostMultiplier:F4}-{metabolicEfficiencyEffectStatistics.MaximumCostMultiplier:F4}"
        );
    }

    internal void Write(MetabolicSelectionDiagnostics metabolicSelectionDiagnostics)
    {
        output.WriteLine(
            $"   Seleccion metabolica | " +
            $"Living Avg: {metabolicSelectionDiagnostics.Overall.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"Parents Avg: {metabolicSelectionDiagnostics.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"Parents: {metabolicSelectionDiagnostics.EffectiveParents} | " +
            $"P10/P50/P90: " +
            $"{metabolicSelectionDiagnostics.Overall.P10Modifier:+0.0000;-0.0000;0.0000}/" +
            $"{metabolicSelectionDiagnostics.Overall.P50Modifier:+0.0000;-0.0000;0.0000}/" +
            $"{metabolicSelectionDiagnostics.Overall.P90Modifier:+0.0000;-0.0000;0.0000}"
        );

        foreach (
            MetabolicRegionSelectionDiagnostics regionDiagnostics
            in metabolicSelectionDiagnostics.Regions
        )
        {
            output.WriteLine(
                $"      {regionDiagnostics.RegionName,-18} | " +
                $"Living: {regionDiagnostics.Living.Count,5} | " +
                $"LAvg: {regionDiagnostics.Living.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"Parents: {regionDiagnostics.Parents.Count,4} | " +
                $"PAvg: {regionDiagnostics.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"B/D/N: {regionDiagnostics.Living.Beneficial}/" +
                $"{regionDiagnostics.Living.Detrimental}/" +
                $"{regionDiagnostics.Living.Neutral}"
            );
        }
    }

    internal void Write(ThermalRegulationSelectionDiagnostics thermalRegulationDiagnostics)
    {
        output.WriteLine(
            $"   Regulacion termica | " +
            $"Living Avg: {thermalRegulationDiagnostics.Overall.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"Parents Avg: {thermalRegulationDiagnostics.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"StressMult: {thermalRegulationDiagnostics.Overall.AverageStressMultiplier:F4} | " +
            $"Fit: {thermalRegulationDiagnostics.Overall.AverageThermalFitness:F3} | " +
            $"Stress: {thermalRegulationDiagnostics.Overall.AverageThermalStress:F3} | " +
            $"Parents: {thermalRegulationDiagnostics.EffectiveParents}"
        );

        foreach (
            ThermalRegulationRegionSelectionDiagnostics thermalRegion
            in thermalRegulationDiagnostics.Regions
        )
        {
            output.WriteLine(
                $"      {thermalRegion.RegionName,-18} | " +
                $"Living: {thermalRegion.Living.Count,5} | " +
                $"LAvg: {thermalRegion.Living.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"PAvg: {thermalRegion.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"Mult: {thermalRegion.Living.AverageStressMultiplier:F4} | " +
                $"Fit: {thermalRegion.Living.AverageThermalFitness:F3} | " +
                $"Stress: {thermalRegion.Living.AverageThermalStress:F3}"
            );
        }
    }

    internal void Write(BodySizeSelectionDiagnostics bodySizeDiagnostics)
    {
        output.WriteLine(
            $"   BodySize energia | " +
            $"Living Avg: {bodySizeDiagnostics.Overall.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"Parents Avg: {bodySizeDiagnostics.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"CapMult: {bodySizeDiagnostics.Overall.AverageEnergyCapacityMultiplier:F4} | " +
            $"BaseMax: {bodySizeDiagnostics.Overall.AverageBaseMaxEnergy:F1} | " +
            $"Max: {bodySizeDiagnostics.Overall.AverageMaxEnergy:F1} | " +
            $"Fill: {bodySizeDiagnostics.Overall.AverageEnergyFillFraction:P1} | " +
            $"Parents: {bodySizeDiagnostics.EffectiveParents}"
        );

        foreach (
            BodySizeRegionSelectionDiagnostics bodySizeRegion
            in bodySizeDiagnostics.Regions
        )
        {
            output.WriteLine(
                $"      {bodySizeRegion.RegionName,-18} | " +
                $"Living: {bodySizeRegion.Living.Count,5} | " +
                $"LAvg: {bodySizeRegion.Living.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"PAvg: {bodySizeRegion.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"CapMult: {bodySizeRegion.Living.AverageEnergyCapacityMultiplier:F4} | " +
                $"GenSize: {bodySizeRegion.Living.AverageGeneticSize:F3} | " +
                $"MaxE: {bodySizeRegion.Living.AverageMaxEnergy:F1}"
            );
        }
    }

    internal void Write(LocomotionSelectionDiagnostics locomotionDiagnostics)
    {
        output.WriteLine(
            $"   Locomotion energia | " +
            $"Living Avg: {locomotionDiagnostics.Overall.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"Parents Avg: {locomotionDiagnostics.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"ActMult: {locomotionDiagnostics.Overall.AverageActivityCostMultiplier:F4} | " +
            $"BaseAct: {locomotionDiagnostics.Overall.AverageBaseActivityCost:F3} | " +
            $"Act: {locomotionDiagnostics.Overall.AverageActivityCost:F3} | " +
            $"EnergyCost: {locomotionDiagnostics.Overall.AverageEnergyCost:F3} | " +
            $"Parents: {locomotionDiagnostics.EffectiveParents}"
        );

        foreach (
            LocomotionRegionSelectionDiagnostics locomotionRegion
            in locomotionDiagnostics.Regions
        )
        {
            output.WriteLine(
                $"      {locomotionRegion.RegionName,-18} | " +
                $"Living: {locomotionRegion.Living.Count,5} | " +
                $"LAvg: {locomotionRegion.Living.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"PAvg: {locomotionRegion.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"ActMult: {locomotionRegion.Living.AverageActivityCostMultiplier:F4} | " +
                $"BaseAct: {locomotionRegion.Living.AverageBaseActivityCost:F3} | " +
                $"Act: {locomotionRegion.Living.AverageActivityCost:F3}"
            );
        }
    }

    internal void Write(FeedingSpecializationSelectionDiagnostics feedingSpecializationDiagnostics)
    {
        output.WriteLine(
            $"   FeedingSpecialization vegetal | " +
            $"Living Avg: {feedingSpecializationDiagnostics.Overall.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"Parents Avg: {feedingSpecializationDiagnostics.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
            $"EnergyMult: {feedingSpecializationDiagnostics.Overall.AveragePlantEnergyMultiplier:F4} | " +
            $"PlantDig: {feedingSpecializationDiagnostics.Overall.AveragePlantDigestionEfficiency:F3} | " +
            $"Assim: {feedingSpecializationDiagnostics.Overall.AverageEffectivePlantEnergyAssimilation:F3} | " +
            $"Fill: {feedingSpecializationDiagnostics.Overall.AverageEnergyFillFraction:P1} | " +
            $"Parents: {feedingSpecializationDiagnostics.EffectiveParents}"
        );

        foreach (
            FeedingSpecializationRegionSelectionDiagnostics feedingRegion
            in feedingSpecializationDiagnostics.Regions
        )
        {
            output.WriteLine(
                $"      {feedingRegion.RegionName,-18} | " +
                $"Living: {feedingRegion.Living.Count,5} | " +
                $"LAvg: {feedingRegion.Living.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"PAvg: {feedingRegion.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"EnergyMult: {feedingRegion.Living.AveragePlantEnergyMultiplier:F4} | " +
                $"PlantDig: {feedingRegion.Living.AveragePlantDigestionEfficiency:F3} | " +
                $"Assim: {feedingRegion.Living.AverageEffectivePlantEnergyAssimilation:F3}"
            );
        }
    }

    internal void Write(MorphologyStatistics morphologyStatistics)
    {
        output.WriteLine(
            $"   Morfologia | " +
            $"Expresados: {morphologyStatistics.ExpressedOrganisms}/{morphologyStatistics.LivingPopulation} | " +
            $"BodyScale: {morphologyStatistics.AverageBodyScale:F3} | " +
            $"StructMag: {morphologyStatistics.AverageStructuralExpressionMagnitude:F4}"
        );

        foreach (
            MorphologyChannelStatistics morphologyChannel
            in morphologyStatistics.Channels
        )
        {
            output.WriteLine(
                $"      {morphologyChannel.Channel,-20} | " +
                $"Expr: {morphologyChannel.ExpressingOrganisms,5} | " +
                $"Avg: {morphologyChannel.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                $"Std: {morphologyChannel.StandardDeviation:F4} | " +
                $"Min: {morphologyChannel.MinimumModifier:+0.0000;-0.0000;0.0000} | " +
                $"Max: {morphologyChannel.MaximumModifier:+0.0000;-0.0000;0.0000}"
            );
        }

        foreach (
            RegionalMorphologyStatistics morphologyRegion
            in morphologyStatistics.Regions
        )
        {
            output.WriteLine(
                $"      {morphologyRegion.RegionName,-18} | " +
                $"Pop: {morphologyRegion.Population,5} | " +
                $"BodyScale: {morphologyRegion.AverageBodyScale:F3} | " +
                $"StructMag: {morphologyRegion.AverageStructuralExpressionMagnitude:F4}"
            );
        }
    }
}
