using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Statistics;

namespace EvolutionSim.Simulation.Telemetry;

internal static class DiagnosticMapper
{
    internal static SimulationGenomeStructureStepResult Map(GenomeStructuralStatistics genomeStructuralStatistics) =>
            new(
                LivingPopulation:
                    genomeStructuralStatistics
                        .LivingPopulation,
                GenomesWithStructuralLoci:
                    genomeStructuralStatistics
                        .GenomesWithStructuralLoci,
                TotalStructuralLoci:
                    genomeStructuralStatistics
                        .TotalStructuralLoci,
                ActiveStructuralLoci:
                    genomeStructuralStatistics
                        .ActiveStructuralLoci,
                InactiveStructuralLoci:
                    genomeStructuralStatistics
                        .InactiveStructuralLoci,
                UniqueFamilies:
                    genomeStructuralStatistics
                        .UniqueFamilies,
                AverageLociPerGenome:
                    genomeStructuralStatistics
                        .AverageLociPerGenome,
                MaximumLociInGenome:
                    genomeStructuralStatistics
                        .MaximumLociInGenome,
                Families:
                    genomeStructuralStatistics
                        .Families
                        .Select(
                            family =>
                                new SimulationGenomeFamilyStepResult(
                                    FamilyId:
                                        family.FamilyId,
                                    CarrierCount:
                                        family.CarrierCount,
                                    CopyCount:
                                        family.CopyCount,
                                    ActiveCopyCount:
                                        family.ActiveCopyCount,
                                    AverageValue:
                                        family.AverageValue
                                )
                        )
                        .ToList()
            );

    internal static SimulationPhenotypeExpressionStepResult Map(PhenotypeExpressionStatistics phenotypeExpressionStatistics) =>
            new(
                LivingPopulation:
                    phenotypeExpressionStatistics
                        .LivingPopulation,
                ExpressedGenomes:
                    phenotypeExpressionStatistics
                        .ExpressedGenomes,
                Channels:
                    phenotypeExpressionStatistics
                        .Channels
                        .Select(
                            channel =>
                                new SimulationPhenotypeChannelStepResult(
                                    Channel:
                                        channel.Channel.ToString(),
                                    ExpressingOrganisms:
                                        channel.ExpressingOrganisms,
                                    AverageModifier:
                                        channel.AverageModifier,
                                    StandardDeviation:
                                        channel.StandardDeviation,
                                    MinimumModifier:
                                        channel.MinimumModifier,
                                    MaximumModifier:
                                        channel.MaximumModifier
                                )
                        )
                        .ToList()
            );

    internal static SimulationMetabolicEfficiencyEffectStepResult Map(MetabolicEfficiencyEffectStatistics metabolicEfficiencyEffectStatistics) =>
            new(
                LivingPopulation:
                    metabolicEfficiencyEffectStatistics
                        .LivingPopulation,
                BeneficialOrganisms:
                    metabolicEfficiencyEffectStatistics
                        .BeneficialOrganisms,
                DetrimentalOrganisms:
                    metabolicEfficiencyEffectStatistics
                        .DetrimentalOrganisms,
                NeutralOrganisms:
                    metabolicEfficiencyEffectStatistics
                        .NeutralOrganisms,
                AverageModifier:
                    metabolicEfficiencyEffectStatistics
                        .AverageModifier,
                AverageCostMultiplier:
                    metabolicEfficiencyEffectStatistics
                        .AverageCostMultiplier,
                MinimumCostMultiplier:
                    metabolicEfficiencyEffectStatistics
                        .MinimumCostMultiplier,
                MaximumCostMultiplier:
                    metabolicEfficiencyEffectStatistics
                        .MaximumCostMultiplier,
                AverageEnergyCostDeltaFraction:
                    metabolicEfficiencyEffectStatistics
                        .AverageEnergyCostDeltaFraction
            );

    internal static SimulationMetabolicSelectionDiagnosticsStepResult Map(MetabolicSelectionDiagnostics metabolicSelectionDiagnostics) =>
            new(
                Population:
                    metabolicSelectionDiagnostics
                        .Population,
                EffectiveParents:
                    metabolicSelectionDiagnostics
                        .EffectiveParents,
                Overall:
                    MapCohort(
                        metabolicSelectionDiagnostics
                            .Overall
                    ),
                Parents:
                    MapCohort(
                        metabolicSelectionDiagnostics
                            .Parents
                    ),
                Regions:
                    metabolicSelectionDiagnostics
                        .Regions
                        .Select(
                            region =>
                                new SimulationMetabolicRegionStepResult(
                                    RegionId:
                                        region.RegionId,
                                    RegionName:
                                        region.RegionName,
                                    Living:
                                        MapCohort(
                                            region.Living
                                        ),
                                    Parents:
                                        MapCohort(
                                            region.Parents
                                        )
                                )
                        )
                        .ToList()
            );

    internal static SimulationThermalRegulationDiagnosticsStepResult Map(ThermalRegulationSelectionDiagnostics thermalRegulationDiagnostics) =>
            new(
                Population:
                    thermalRegulationDiagnostics
                        .Population,

                EffectiveParents:
                    thermalRegulationDiagnostics
                        .EffectiveParents,

                Overall:
                    MapThermalRegulationCohort(
                        thermalRegulationDiagnostics
                            .Overall
                    ),

                Parents:
                    MapThermalRegulationCohort(
                        thermalRegulationDiagnostics
                            .Parents
                    ),

                Regions:
                    thermalRegulationDiagnostics
                        .Regions
                        .Select(
                            region =>
                                new SimulationThermalRegulationRegionStepResult(
                                    RegionId:
                                        region.RegionId,

                                    RegionName:
                                        region.RegionName,

                                    Living:
                                        MapThermalRegulationCohort(
                                            region.Living
                                        ),

                                    Parents:
                                        MapThermalRegulationCohort(
                                            region.Parents
                                        )
                                )
                        )
                        .ToList()
            );

    internal static SimulationBodySizeDiagnosticsStepResult Map(BodySizeSelectionDiagnostics bodySizeDiagnostics) =>
            new(
                Population:
                    bodySizeDiagnostics
                        .Population,

                EffectiveParents:
                    bodySizeDiagnostics
                        .EffectiveParents,

                Overall:
                    MapBodySizeCohort(
                        bodySizeDiagnostics
                            .Overall
                    ),

                Parents:
                    MapBodySizeCohort(
                        bodySizeDiagnostics
                            .Parents
                    ),

                Regions:
                    bodySizeDiagnostics
                        .Regions
                        .Select(
                            region =>
                                new SimulationBodySizeRegionStepResult(
                                    RegionId:
                                        region.RegionId,

                                    RegionName:
                                        region.RegionName,

                                    Living:
                                        MapBodySizeCohort(
                                            region.Living
                                        ),

                                    Parents:
                                        MapBodySizeCohort(
                                            region.Parents
                                        )
                                )
                        )
                        .ToList()
            );

    internal static SimulationLocomotionDiagnosticsStepResult Map(LocomotionSelectionDiagnostics locomotionDiagnostics) =>
            new(
                Population:
                    locomotionDiagnostics
                        .Population,

                EffectiveParents:
                    locomotionDiagnostics
                        .EffectiveParents,

                Overall:
                    MapLocomotionCohort(
                        locomotionDiagnostics
                            .Overall
                    ),

                Parents:
                    MapLocomotionCohort(
                        locomotionDiagnostics
                            .Parents
                    ),

                Regions:
                    locomotionDiagnostics
                        .Regions
                        .Select(
                            region =>
                                new SimulationLocomotionRegionStepResult(
                                    RegionId:
                                        region.RegionId,

                                    RegionName:
                                        region.RegionName,

                                    Living:
                                        MapLocomotionCohort(
                                            region.Living
                                        ),

                                    Parents:
                                        MapLocomotionCohort(
                                            region.Parents
                                        )
                                )
                        )
                        .ToList()
            );

    internal static SimulationFeedingSpecializationDiagnosticsStepResult Map(FeedingSpecializationSelectionDiagnostics feedingSpecializationDiagnostics) =>
            new(
                Population:
                    feedingSpecializationDiagnostics
                        .Population,

                EffectiveParents:
                    feedingSpecializationDiagnostics
                        .EffectiveParents,

                Overall:
                    MapFeedingSpecializationCohort(
                        feedingSpecializationDiagnostics
                            .Overall
                    ),

                Parents:
                    MapFeedingSpecializationCohort(
                        feedingSpecializationDiagnostics
                            .Parents
                    ),

                Regions:
                    feedingSpecializationDiagnostics
                        .Regions
                        .Select(
                            region =>
                                new SimulationFeedingSpecializationRegionStepResult(
                                    RegionId:
                                        region.RegionId,

                                    RegionName:
                                        region.RegionName,

                                    Living:
                                        MapFeedingSpecializationCohort(
                                            region.Living
                                        ),

                                    Parents:
                                        MapFeedingSpecializationCohort(
                                            region.Parents
                                        )
                                )
                        )
                        .ToList()
            );

    internal static SimulationMorphologyDiagnosticsStepResult Map(MorphologyStatistics morphologyStatistics) =>
            new(
                LivingPopulation:
                    morphologyStatistics
                        .LivingPopulation,

                ExpressedOrganisms:
                    morphologyStatistics
                        .ExpressedOrganisms,

                AverageBodyScale:
                    morphologyStatistics
                        .AverageBodyScale,

                AverageStructuralExpressionMagnitude:
                    morphologyStatistics
                        .AverageStructuralExpressionMagnitude,

                Channels:
                    morphologyStatistics
                        .Channels
                        .Select(
                            MapMorphologyChannel
                        )
                        .ToList(),

                Regions:
                    morphologyStatistics
                        .Regions
                        .Select(
                            region =>
                                new SimulationRegionalMorphologyStepResult(
                                    RegionId:
                                        region.RegionId,

                                    RegionName:
                                        region.RegionName,

                                    Population:
                                        region.Population,

                                    AverageBodyScale:
                                        region.AverageBodyScale,

                                    AverageStructuralExpressionMagnitude:
                                        region.AverageStructuralExpressionMagnitude,

                                    Channels:
                                        region
                                            .Channels
                                            .Select(
                                                MapMorphologyChannel
                                            )
                                            .ToList()
                                )
                        )
                        .ToList()
            );

    internal static SimulationMorphologyDivergenceStepResult
        MapMorphologyDivergence(
            MorphologyDivergenceAnalysis analysis)
    {
        return new SimulationMorphologyDivergenceStepResult(
            Population:
                analysis.Population,

            RegionalGroups:
                analysis
                    .RegionalGroups
                    .Select(
                        MapMorphologyGroup
                    )
                    .ToList(),

            RegionalComparisons:
                analysis
                    .RegionalComparisons
                    .Select(
                        MapMorphologyComparison
                    )
                    .ToList(),

            SpeciesGroups:
                analysis
                    .SpeciesGroups
                    .Select(
                        MapMorphologyGroup
                    )
                    .ToList(),

            SpeciesComparisons:
                analysis
                    .SpeciesComparisons
                    .Select(
                        MapMorphologyComparison
                    )
                    .ToList(),

            SpeciesAssignment:
                analysis.SpeciesAssignment
                is null

                    ?

                    null

                    :

                    new SimulationSpeciesMorphologyAssignmentStepResult(
                        Population:
                            analysis
                                .SpeciesAssignment
                                .Population,

                        OfficialSpeciesPopulationSum:
                            analysis
                                .SpeciesAssignment
                                .OfficialSpeciesPopulationSum,

                        CapacitiesMatchPopulation:
                            analysis
                                .SpeciesAssignment
                                .CapacitiesMatchPopulation,

                        AssignedPopulation:
                            analysis
                                .SpeciesAssignment
                                .AssignedPopulation,

                        DirectNearestAssignments:
                            analysis
                                .SpeciesAssignment
                                .DirectNearestAssignments,

                        DirectNearestAssignmentFraction:
                            analysis
                                .SpeciesAssignment
                                .DirectNearestAssignmentFraction,

                        MeanAssignedGeneticDistance:
                            analysis
                                .SpeciesAssignment
                                .MeanAssignedGeneticDistance
                    )
        );
    }


    private static SimulationMorphologyGroupStepResult
        MapMorphologyGroup(
            MorphologyGroupSummary group)
    {
        return new SimulationMorphologyGroupStepResult(
            GroupId:
                group.GroupId,

            Name:
                group.Name,

            Population:
                group.Population,

            Dimensions:
                group
                    .Dimensions
                    .Values
                    .OrderBy(
                        dimension =>
                            MorphologyDimensionOrder(
                                dimension.Name
                            )
                    )
                    .Select(
                        dimension =>
                            new SimulationMorphologyGroupDimensionStepResult(
                                Name:
                                    dimension.Name,

                                Average:
                                    dimension.Average,

                                StandardDeviation:
                                    dimension.StandardDeviation,

                                Minimum:
                                    dimension.Minimum,

                                Maximum:
                                    dimension.Maximum
                            )
                    )
                    .ToList()
        );
    }


    private static SimulationMorphologyDivergenceComparisonStepResult
        MapMorphologyComparison(
            MorphologyDivergenceComparison comparison)
    {
        return new SimulationMorphologyDivergenceComparisonStepResult(
            GroupAId:
                comparison.GroupAId,

            GroupAName:
                comparison.GroupAName,

            GroupAPopulation:
                comparison.GroupAPopulation,

            GroupBId:
                comparison.GroupBId,

            GroupBName:
                comparison.GroupBName,

            GroupBPopulation:
                comparison.GroupBPopulation,

            StandardizedEffectDistance:
                comparison.StandardizedEffectDistance,

            Dimensions:
                comparison
                    .Dimensions
                    .Select(
                        dimension =>
                            new SimulationMorphologyDimensionDivergenceStepResult(
                                Name:
                                    dimension.Name,

                                AverageA:
                                    dimension.AverageA,

                                AverageB:
                                    dimension.AverageB,

                                Delta:
                                    dimension.Delta,

                                PopulationStandardDeviation:
                                    dimension.PopulationStandardDeviation,

                                ZDelta:
                                    dimension.ZDelta,

                                ContributionPercent:
                                    dimension.ContributionPercent
                            )
                    )
                    .ToList()
        );
    }


    private static int MorphologyDimensionOrder(
        string name)
    {
        return name switch
        {
            "BodyScale" =>
                0,

            "LimbLength" =>
                1,

            "LimbRobustness" =>
                2,

            "Insulation" =>
                3,

            "JawStrength" =>
                4,

            "DigestiveStructure" =>
                5,

            _ =>
                int.MaxValue
        };
    }


    private static SimulationMorphologyChannelStepResult
        MapMorphologyChannel(
            MorphologyChannelStatistics channel)
    {
        return new SimulationMorphologyChannelStepResult(
            Channel:
                channel.Channel.ToString(),

            ExpressingOrganisms:
                channel.ExpressingOrganisms,

            AverageModifier:
                channel.AverageModifier,

            StandardDeviation:
                channel.StandardDeviation,

            MinimumModifier:
                channel.MinimumModifier,

            MaximumModifier:
                channel.MaximumModifier
        );
    }


    private static SimulationFeedingSpecializationCohortStepResult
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


    private static SimulationLocomotionCohortStepResult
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


    private static SimulationBodySizeCohortStepResult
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


    private static SimulationThermalRegulationCohortStepResult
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


    private static SimulationMetabolicCohortStepResult MapCohort(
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
