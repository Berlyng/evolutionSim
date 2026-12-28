using EvolutionSim.Ecology;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Statistics;
using EvolutionSim.World;

namespace EvolutionSim.Simulation.Telemetry;

internal sealed class StepTelemetry
{
    private readonly SpeciesHistoryTracker _speciesHistoryTracker;
    private readonly PhylogenyBuilder _phylogenyBuilder;
    private readonly GenomeStructuralStatisticsCalculator
        _genomeStructuralStatisticsCalculator;

    private readonly PhenotypeExpressionStatisticsCalculator
        _phenotypeExpressionStatisticsCalculator;

    private readonly MetabolicEfficiencyEffectStatisticsCalculator
        _metabolicEfficiencyEffectStatisticsCalculator;

    private readonly MetabolicSelectionDiagnosticsCalculator
        _metabolicSelectionDiagnosticsCalculator;

    private readonly PopulationBoomBustDiagnosticsTracker
        _populationBoomBustDiagnosticsTracker;

    private readonly ThermalRegulationSelectionDiagnosticsCalculator
        _thermalRegulationSelectionDiagnosticsCalculator;

    private readonly BodySizeSelectionDiagnosticsCalculator
        _bodySizeSelectionDiagnosticsCalculator;

    private readonly LocomotionSelectionDiagnosticsCalculator
        _locomotionSelectionDiagnosticsCalculator;

    private readonly FeedingSpecializationSelectionDiagnosticsCalculator
        _feedingSpecializationSelectionDiagnosticsCalculator;

    private readonly MorphologyStatisticsCalculator
        _morphologyStatisticsCalculator;

    private readonly MorphologyDivergenceCalculator
        _morphologyDivergenceCalculator;

    internal StepTelemetry(SpeciesHistoryTracker history)
    {
        _speciesHistoryTracker = history;
        _phylogenyBuilder =
            new PhylogenyBuilder();

        _genomeStructuralStatisticsCalculator =
            new GenomeStructuralStatisticsCalculator();

        _phenotypeExpressionStatisticsCalculator =
            new PhenotypeExpressionStatisticsCalculator();

        _metabolicEfficiencyEffectStatisticsCalculator =
            new MetabolicEfficiencyEffectStatisticsCalculator();

        _metabolicSelectionDiagnosticsCalculator =
            new MetabolicSelectionDiagnosticsCalculator();

        _populationBoomBustDiagnosticsTracker =
            new PopulationBoomBustDiagnosticsTracker();

        _thermalRegulationSelectionDiagnosticsCalculator =
            new ThermalRegulationSelectionDiagnosticsCalculator();

        _bodySizeSelectionDiagnosticsCalculator =
            new BodySizeSelectionDiagnosticsCalculator();

        _locomotionSelectionDiagnosticsCalculator =
            new LocomotionSelectionDiagnosticsCalculator();

        _feedingSpecializationSelectionDiagnosticsCalculator =
            new FeedingSpecializationSelectionDiagnosticsCalculator();

        _morphologyStatisticsCalculator =
            new MorphologyStatisticsCalculator();

        _morphologyDivergenceCalculator =
            new MorphologyDivergenceCalculator(
                new GeneticDistanceCalculator()
            );
    }

    internal static Dictionary<int, int> CountDeaths(SimulationState state)
    {
        // ========================================================
        // DIAGNÓSTICO: MUERTES POR REGIÓN
        // ========================================================
        //
        // Agrupamos los organismos muertos por la región donde
        // se encontraban al final del ciclo, justo antes de
        // eliminarlos de la población.
        //
        // No se ejecuta ninguna lógica adicional sobre ellos.
        //

        Dictionary<int, int> deathsByRegion =
            state.World.Regions
                .ToDictionary(
                    region =>
                        region.Id,

                    region =>
                        0
                );


        foreach (
            Organism deadOrganism
            in state.Population.Where(
                organism =>
                    !organism.IsAlive
            )
        )
        {
            if (
                deathsByRegion.ContainsKey(
                    deadOrganism.RegionId
                )
            )
            {
                deathsByRegion[
                    deadOrganism.RegionId
                ]++;
            }
        }
        return deathsByRegion;
    }

    internal (PopulationBoomBustDiagnostics Diagnostics, SimulationBoomBustDiagnosticsStepResult Result)
        CaptureDemography(SimulationState state, int cycle, int births, int deaths,
            List<PlantResourceRegionStatistics> plantResourceStatistics,
            Dictionary<int, int> birthsByRegion, Dictionary<int, int> deathsByRegion)
    {
        // ========================================================
        // DIAGNÓSTICO PASIVO: BOOM / BUST POBLACIONAL
        // ========================================================
        //
        // Se calcula DESPUÉS de reproducción y remoción de muertos,
        // usando el balance vegetal ya capturado durante este ciclo.
        //
        // No consume Random y no modifica ninguna regla ecológica.
        // Los umbrales son únicamente etiquetas diagnósticas.
        //

        PopulationBoomBustDiagnostics
            boomBustDiagnostics =
                _populationBoomBustDiagnosticsTracker.Calculate(
                    cycle:
                        cycle,

                    finalPopulation:
                        state.Population.Count,

                    births:
                        births,

                    deaths:
                        deaths,

                    plantStatistics:
                        plantResourceStatistics,

                    birthsByRegion:
                        birthsByRegion,

                    deathsByRegion:
                        deathsByRegion
                );


        SimulationBoomBustDiagnosticsStepResult
            boomBustDiagnosticsResult =
                DiagnosticMapper.MapBoomBustDiagnostics(
                    boomBustDiagnostics
                );
        return (boomBustDiagnostics, boomBustDiagnosticsResult);
    }

    private static List<SimulationRegionStepResult> Regions(SimulationState state, CarcassSystem carcassSystem,
        Dictionary<int, int> birthsByRegion, Dictionary<int, int> deathsByRegion)
    {
        List<SimulationRegionStepResult> regionResults =
            state.World.Regions
                .Select(
                    region =>
                    {
                        List<Organism> regionalPopulation =
                            state.Population
                                .Where(
                                    organism =>
                                        organism.RegionId == region.Id
                                )
                                .ToList();

                        double averageOptimalTemperature =
                            regionalPopulation.Count > 0
                                ? regionalPopulation.Average(organism => organism.OptimalTemperature)
                                : 0;

                        double averageThermalTolerance =
                            regionalPopulation.Count > 0
                                ? regionalPopulation.Average(organism => organism.ThermalTolerance)
                                : 0;

                        double averageSpeed =
                            regionalPopulation.Count > 0
                                ? regionalPopulation.Average(organism => organism.Speed)
                                : 0;

                        double averageSize =
                            regionalPopulation.Count > 0
                                ? regionalPopulation.Average(organism => organism.Size)
                                : 0;

                        double averageMetabolism =
                            regionalPopulation.Count > 0
                                ? regionalPopulation.Average(organism => organism.Metabolism)
                                : 0;

                        double averageScavengingDrive =
                            regionalPopulation.Count > 0
                                ? regionalPopulation.Average(organism => organism.ScavengingDrive)
                                : 0;

                        double averageExplorationDrive =
                            regionalPopulation.Count > 0
                                ? regionalPopulation.Average(organism => organism.ExplorationDrive)
                                : 0;

                        double averageMateSelectivity =
                            regionalPopulation.Count > 0
                                ? regionalPopulation.Average(organism => organism.MateSelectivity)
                                : 0;

                        List<SimulationPatchStepResult> patchResults =
                            region.Patches
                                .Select(
                                    patch =>
                                    {
                                        int patchPopulation =
                                            regionalPopulation.Count(
                                                organism =>
                                                    organism.PatchId == patch.Id
                                            );

                                        double localTemperature =
                                            patch.GetLocalTemperature(
                                                region.Temperature
                                            );

                                        return new SimulationPatchStepResult(
                                            PatchId: patch.Id,
                                            RegionId: region.Id,
                                            Name: patch.Name,
                                            LocalTemperature: localTemperature,
                                            Population: patchPopulation,
                                            PlantBiomass: patch.Plants.Biomass,
                                            PlantEnergyDensity: patch.Plants.EnergyDensity,
                                            PlantToughness: patch.Plants.Toughness,
                                            CarcassBiomass: carcassSystem.GetPatchBiomass(patch.Id)
                                        );
                                    }
                                )
                                .OrderBy(patch => patch.PatchId)
                                .ToList();

                        return new SimulationRegionStepResult(
                            RegionId: region.Id,
                            Name: region.Name,
                            Temperature: region.Temperature,
                            Population: regionalPopulation.Count,
                            Births: birthsByRegion[region.Id],
                            Deaths: deathsByRegion[region.Id],
                            PlantBiomass: region.TotalPlantBiomass,
                            CarcassBiomass: carcassSystem.GetRegionalBiomass(state.World, region.Id),
                            AverageOptimalTemperature: averageOptimalTemperature,
                            AverageThermalTolerance: averageThermalTolerance,
                            AverageSpeed: averageSpeed,
                            AverageSize: averageSize,
                            AverageMetabolism: averageMetabolism,
                            AverageScavengingDrive: averageScavengingDrive,
                            AverageExplorationDrive: averageExplorationDrive,
                            AverageMateSelectivity: averageMateSelectivity,
                            Patches: patchResults
                        );
                    }
                )
                .ToList();
        return regionResults;
    }

    private (List<SimulationSpeciesStepResult> Species, List<SimulationSpeciesHistoryStepResult> History,
        List<SimulationSpeciesHistoryEventStepResult> Events, SimulationPhylogenyStepResult Phylogeny)
        Lineage(SimulationState state, int cycle)
    {
        List<SimulationSpeciesStepResult> speciesResults =
            state.DetectedSpecies
                .Select(
                    species =>
                        new SimulationSpeciesStepResult(
                            SpeciesId: species.SpeciesId,
                            ParentSpeciesId: species.ParentSpeciesId,
                            FirstDetectedCycle: species.FirstDetectedCycle,
                            Population: species.Population,
                            AverageDistanceToCentroid: species.AverageDistanceToCentroid,
                            Speed: species.Centroid.Speed,
                            Size: species.Centroid.Size,
                            Metabolism: species.Centroid.Metabolism,
                            OptimalTemperature: species.Centroid.OptimalTemperature,
                            ThermalTolerance: species.Centroid.ThermalTolerance,
                            MeatAdaptation: species.Centroid.MeatAdaptation,
                            PredatoryDrive: species.Centroid.PredatoryDrive,
                            ExplorationDrive: species.Centroid.ExplorationDrive,
                            RiskTolerance: species.Centroid.RiskTolerance,
                            ScavengingDrive: species.Centroid.ScavengingDrive,
                            MateSelectivity: species.Centroid.MateSelectivity
                        )
                )
                .ToList();


        List<SimulationSpeciesHistoryStepResult>
            speciesHistoryResults =
                _speciesHistoryTracker
                    .GetHistories()
                    .Select(
                        history =>
                            new SimulationSpeciesHistoryStepResult(
                                SpeciesId:
                                    history.SpeciesId,
                                ParentSpeciesId:
                                    history.ParentSpeciesId,
                                FirstObservedCycle:
                                    history.FirstObservedCycle,
                                ConfirmedCycle:
                                    history.ConfirmedCycle,
                                LastConfirmedCycle:
                                    history.LastConfirmedCycle,
                                EndCycle:
                                    history.EndCycle,
                                IsActive:
                                    history.IsActive,
                                DetectionCount:
                                    history.DetectionCount,
                                LatestPopulation:
                                    history.LatestPopulation,
                                PeakPopulation:
                                    history.PeakPopulation,
                                PeakPopulationCycle:
                                    history.PeakPopulationCycle,
                                LatestAverageDistanceToCentroid:
                                    history.LatestAverageDistanceToCentroid,
                                LatestSpeed:
                                    history.LatestSpeed,
                                LatestSize:
                                    history.LatestSize,
                                LatestMetabolism:
                                    history.LatestMetabolism,
                                LatestOptimalTemperature:
                                    history.LatestOptimalTemperature,
                                LatestThermalTolerance:
                                    history.LatestThermalTolerance,
                                LatestMeatAdaptation:
                                    history.LatestMeatAdaptation,
                                LatestPredatoryDrive:
                                    history.LatestPredatoryDrive,
                                LatestExplorationDrive:
                                    history.LatestExplorationDrive,
                                LatestRiskTolerance:
                                    history.LatestRiskTolerance,
                                LatestScavengingDrive:
                                    history.LatestScavengingDrive,
                                LatestMateSelectivity:
                                    history.LatestMateSelectivity,
                                Observations:
                                    history.Observations
                                        .Select(
                                            observation =>
                                                new SimulationSpeciesHistoryObservationStepResult(
                                                    Cycle:
                                                        observation.Cycle,
                                                    Population:
                                                        observation.Population,
                                                    AverageDistanceToCentroid:
                                                        observation.AverageDistanceToCentroid,
                                                    Speed:
                                                        observation.Speed,
                                                    Size:
                                                        observation.Size,
                                                    Metabolism:
                                                        observation.Metabolism,
                                                    OptimalTemperature:
                                                        observation.OptimalTemperature,
                                                    ThermalTolerance:
                                                        observation.ThermalTolerance,
                                                    MeatAdaptation:
                                                        observation.MeatAdaptation,
                                                    PredatoryDrive:
                                                        observation.PredatoryDrive,
                                                    ExplorationDrive:
                                                        observation.ExplorationDrive,
                                                    RiskTolerance:
                                                        observation.RiskTolerance,
                                                    ScavengingDrive:
                                                        observation.ScavengingDrive,
                                                    MateSelectivity:
                                                        observation.MateSelectivity,
                                                    RegionPopulations:
                                                        new Dictionary<int, int>(
                                                            observation.RegionPopulations
                                                        )
                                                )
                                        )
                                        .ToList()
                            )
                    )
                    .ToList();


        List<SimulationSpeciesHistoryEventStepResult>
            speciesHistoryEventResults =
                _speciesHistoryTracker
                    .GetEvents()
                    .Select(
                        historyEvent =>
                            new SimulationSpeciesHistoryEventStepResult(
                                Cycle:
                                    historyEvent.Cycle,
                                Type:
                                    historyEvent.Type.ToString(),
                                SpeciesId:
                                    historyEvent.SpeciesId,
                                RelatedSpeciesId:
                                    historyEvent.RelatedSpeciesId,
                                Description:
                                    historyEvent.Description
                            )
                    )
                    .ToList();



        PhylogenySnapshot phylogenySnapshot =
            _phylogenyBuilder.Build(
                currentCycle:
                    cycle,
                histories:
                    _speciesHistoryTracker
                        .GetHistories()
            );


        SimulationPhylogenyStepResult
            phylogenyResult =
                new(
                    CurrentCycle:
                        phylogenySnapshot.CurrentCycle,
                    MaximumDepth:
                        phylogenySnapshot.MaximumDepth,
                    RootSpeciesIds:
                        phylogenySnapshot.RootSpeciesIds
                            .ToList(),
                    Nodes:
                        phylogenySnapshot.Nodes
                            .Select(
                                node =>
                                    new SimulationPhylogenyNodeStepResult(
                                        SpeciesId:
                                            node.SpeciesId,
                                        ParentSpeciesId:
                                            node.ParentSpeciesId,
                                        Depth:
                                            node.Depth,
                                        FirstObservedCycle:
                                            node.FirstObservedCycle,
                                        ConfirmedCycle:
                                            node.ConfirmedCycle,
                                        LastConfirmedCycle:
                                            node.LastConfirmedCycle,
                                        EndCycle:
                                            node.EndCycle,
                                        IsActive:
                                            node.IsActive,
                                        LatestPopulation:
                                            node.LatestPopulation,
                                        PeakPopulation:
                                            node.PeakPopulation,
                                        DirectDescendantCount:
                                            node.DirectDescendantCount
                                    )
                            )
                            .ToList(),
                    Edges:
                        phylogenySnapshot.Edges
                            .Select(
                                edge =>
                                    new SimulationPhylogenyEdgeStepResult(
                                        ParentSpeciesId:
                                            edge.ParentSpeciesId,
                                        ChildSpeciesId:
                                            edge.ChildSpeciesId,
                                        BranchCycle:
                                            edge.BranchCycle
                                    )
                            )
                            .ToList()
                );
        return (speciesResults, speciesHistoryResults, speciesHistoryEventResults, phylogenyResult);
    }

    private static (List<SimulationMigrationRouteStepResult> Routes, List<SimulationPatchMovementRouteStepResult> Local,
        List<SimulationRegionConnectionStepResult> Regions, List<SimulationPatchConnectionStepResult> Patches)
        Movement(SimulationState state, MigrationSystem migrationSystem, PatchMovementSystem patchMovementSystem)
    {
        List<SimulationMigrationRouteStepResult>
            migrationRouteResults =
                migrationSystem.LastMigrationRoutes
                    .Select(
                        route =>
                            new SimulationMigrationRouteStepResult(
                                OriginRegionId:
                                    route.OriginRegionId,
                                OriginRegionName:
                                    route.OriginRegionName,
                                DestinationRegionId:
                                    route.DestinationRegionId,
                                DestinationRegionName:
                                    route.DestinationRegionName,
                                Count:
                                    route.Count,
                                AverageThermalFitness:
                                    route.AverageThermalFitness
                            )
                    )
                    .ToList();


        List<SimulationPatchMovementRouteStepResult>
            localMovementRouteResults =
                patchMovementSystem.LastMovementRoutes
                    .Select(
                        route =>
                            new SimulationPatchMovementRouteStepResult(
                                OriginPatchId:
                                    route.OriginPatchId,
                                OriginPatchName:
                                    route.OriginPatchName,
                                DestinationPatchId:
                                    route.DestinationPatchId,
                                DestinationPatchName:
                                    route.DestinationPatchName,
                                Count:
                                    route.Count
                            )
                    )
                    .ToList();


        List<SimulationRegionConnectionStepResult>
            regionConnectionResults =
                new();


        foreach (
            Region region
            in state.World.Regions
        )
        {
            foreach (
                RegionConnection connection
                in state.World.GetConnections(
                    region.Id
                )
            )
            {
                int otherRegionId =
                    connection.GetOtherRegionId(
                        region.Id
                    );


                if (
                    region.Id
                    >=
                    otherRegionId
                )
                {
                    continue;
                }


                Region otherRegion =
                    state.World.GetRegion(
                        otherRegionId
                    );


                regionConnectionResults.Add(
                    new SimulationRegionConnectionStepResult(
                        RegionAId:
                            region.Id,
                        RegionAName:
                            region.Name,
                        RegionBId:
                            otherRegion.Id,
                        RegionBName:
                            otherRegion.Name,
                        MigrationDifficulty:
                            connection.MigrationDifficulty,
                        EnergyCost:
                            connection.EnergyCost
                    )
                );
            }
        }


        List<SimulationPatchConnectionStepResult>
            patchConnectionResults =
                new();


        foreach (
            Patch patch
            in state.World.Patches
        )
        {
            foreach (
                PatchConnection connection
                in state.World.GetPatchConnections(
                    patch.Id
                )
            )
            {
                int otherPatchId =
                    connection.GetOtherPatchId(
                        patch.Id
                    );


                if (
                    patch.Id
                    >=
                    otherPatchId
                )
                {
                    continue;
                }


                Patch otherPatch =
                    state.World.GetPatch(
                        otherPatchId
                    );


                patchConnectionResults.Add(
                    new SimulationPatchConnectionStepResult(
                        PatchAId:
                            patch.Id,
                        PatchAName:
                            patch.Name,
                        PatchBId:
                            otherPatch.Id,
                        PatchBName:
                            otherPatch.Name,
                        MovementDifficulty:
                            connection.MovementDifficulty,
                        EnergyCost:
                            connection.EnergyCost
                    )
                );
            }
        }
        return (migrationRouteResults, localMovementRouteResults, regionConnectionResults, patchConnectionResults);
    }

    internal sealed record Snapshot(SimulationStepResult Result,
        MorphologyDivergenceAnalysis? MorphologyDivergence,
        MetabolicEfficiencyEffectStatistics MetabolicEfficiencyEffectStatistics,
        MetabolicSelectionDiagnostics MetabolicSelectionDiagnostics,
        ThermalRegulationSelectionDiagnostics ThermalRegulationDiagnostics,
        BodySizeSelectionDiagnostics BodySizeDiagnostics,
        LocomotionSelectionDiagnostics LocomotionDiagnostics,
        FeedingSpecializationSelectionDiagnostics FeedingSpecializationDiagnostics,
        MorphologyStatistics MorphologyStatistics);

    internal Snapshot Build(SimulationState state, int cycle, int births, int deaths, FeedingResult feedingResult,
        int migrations, int localMovements, CarcassSystem carcassSystem, SpeciesDetectionSystem speciesDetectionSystem,
        int speciesDetectionInterval, MigrationSystem migrationSystem, PatchMovementSystem patchMovementSystem,
        Dictionary<int, int> birthsByRegion, Dictionary<int, int> deathsByRegion, SimulationBoomBustDiagnosticsStepResult boomBustDiagnosticsResult)
    {
        MorphologyDivergenceAnalysis?
            morphologyDivergence =
                null;


        if (
            cycle
            %
            speciesDetectionInterval
            ==
            0
            &&
            state.Population.Count
            >
            0
        )
        {
            morphologyDivergence =
                _morphologyDivergenceCalculator
                    .Calculate(
                        world:
                            state.World,

                        population:
                            state.Population,

                        detectedSpecies:
                            state.DetectedSpecies,

                        calculateSpeciesComparisons:
                            true
                    );
        }


        // ========================================================
        // RESULTADO ESTRUCTURADO DEL CICLO
        // ========================================================
        //
        // Snapshot liviano y pasivo para consumidores externos
        // (WPF, tests, replay, telemetría). No consume Random y no
        // modifica el estado de la simulación.
        //

        double stepAverageGeneration =
            state.Population.Count > 0

                ?

                state.Population.Average(
                    organism =>
                        organism.Generation
                )

                :

                0;
        var regionResults = Regions(state, carcassSystem, birthsByRegion, deathsByRegion);
        var (speciesResults, speciesHistoryResults, speciesHistoryEventResults, phylogenyResult) = Lineage(state, cycle);
        GenomeStructuralStatistics
            genomeStructuralStatistics =
                _genomeStructuralStatisticsCalculator
                    .Calculate(
                        state.Population
                    );
        var genomeStructureResult = DiagnosticMapper.Map(genomeStructuralStatistics);

        PhenotypeExpressionStatistics
            phenotypeExpressionStatistics =
                _phenotypeExpressionStatisticsCalculator
                    .Calculate(
                        state.Population
                    );
        var phenotypeExpressionResult = DiagnosticMapper.Map(phenotypeExpressionStatistics);

        MetabolicEfficiencyEffectStatistics
            metabolicEfficiencyEffectStatistics =
                _metabolicEfficiencyEffectStatisticsCalculator
                    .Calculate(
                        state.Population
                    );
        var metabolicEfficiencyEffectResult = DiagnosticMapper.Map(metabolicEfficiencyEffectStatistics);

        HashSet<Guid>
            effectiveParentIds =
                state.Population
                    .Where(
                        organism =>
                            organism.Generation
                            >
                            0
                            &&
                            organism.Age
                            ==
                            0
                    )
                    .SelectMany(
                        organism =>
                            new[]
                            {
                                organism.ParentAId,
                                organism.ParentBId
                            }
                    )
                    .Where(
                        parentId =>
                            parentId.HasValue
                    )
                    .Select(
                        parentId =>
                            parentId!.Value
                    )
                    .ToHashSet();


        List<Organism>
            effectiveParents =
                state.Population
                    .Where(
                        organism =>
                            effectiveParentIds.Contains(
                                organism.Id
                            )
                    )
                    .ToList();
        MetabolicSelectionDiagnostics
            metabolicSelectionDiagnostics =
                _metabolicSelectionDiagnosticsCalculator
                    .Calculate(
                        state.World,
                        state.Population,
                        effectiveParents
                    );
        var metabolicSelectionDiagnosticsResult = DiagnosticMapper.Map(metabolicSelectionDiagnostics);

        ThermalRegulationSelectionDiagnostics
            thermalRegulationDiagnostics =
                _thermalRegulationSelectionDiagnosticsCalculator
                    .Calculate(
                        state.World,
                        state.Population,
                        effectiveParents
                    );
        var thermalRegulationDiagnosticsResult = DiagnosticMapper.Map(thermalRegulationDiagnostics);

        BodySizeSelectionDiagnostics
            bodySizeDiagnostics =
                _bodySizeSelectionDiagnosticsCalculator
                    .Calculate(
                        state.World,
                        state.Population,
                        effectiveParents
                    );
        var bodySizeDiagnosticsResult = DiagnosticMapper.Map(bodySizeDiagnostics);

        LocomotionSelectionDiagnostics
            locomotionDiagnostics =
                _locomotionSelectionDiagnosticsCalculator
                    .Calculate(
                        state.World,
                        state.Population,
                        effectiveParents
                    );
        var locomotionDiagnosticsResult = DiagnosticMapper.Map(locomotionDiagnostics);

        FeedingSpecializationSelectionDiagnostics
            feedingSpecializationDiagnostics =
                _feedingSpecializationSelectionDiagnosticsCalculator
                    .Calculate(
                        state.World,
                        state.Population,
                        effectiveParents
                    );
        var feedingSpecializationDiagnosticsResult = DiagnosticMapper.Map(feedingSpecializationDiagnostics);

        MorphologyStatistics
            morphologyStatistics =
                _morphologyStatisticsCalculator
                    .Calculate(
                        state.World,
                        state.Population
                    );
        var morphologyDiagnosticsResult = DiagnosticMapper.Map(morphologyStatistics);
        var (migrationRouteResults, localMovementRouteResults, regionConnectionResults, patchConnectionResults) =
            Movement(state, migrationSystem, patchMovementSystem);
        SimulationMorphologyDivergenceStepResult?
            morphologyDivergenceResult =
                morphologyDivergence
                is null

                    ?

                    null

                    :

                    DiagnosticMapper.MapMorphologyDivergence(
                        morphologyDivergence
                    );


        var stepResult =
            new SimulationStepResult(
                Cycle: cycle,
                Population: state.Population.Count,
                Births: births,
                Deaths: deaths,
                HuntingKills: feedingResult.HuntingKills,
                HuntingAttempts: feedingResult.HuntingAttempts,
                ScavengingActions: feedingResult.ScavengingActions,
                GrazingActions: feedingResult.GrazingActions,
                CarcassBiomass: carcassSystem.GetTotalBiomass(),
                HuntingEnergySpent: feedingResult.HuntingEnergySpent,
                Migrations: migrations,
                LocalMovements: localMovements,
                AverageGeneration: stepAverageGeneration,
                SpeciesDetectionRan: cycle % speciesDetectionInterval == 0,
                PendingSpeciesCandidates: speciesDetectionSystem.PendingCandidateCount,
                Regions: regionResults,
                Species: speciesResults,
                MigrationRoutes: migrationRouteResults,
                LocalMovementRoutes: localMovementRouteResults,
                RegionConnections: regionConnectionResults,
                PatchConnections: patchConnectionResults,
                SpeciesHistory: speciesHistoryResults,
                SpeciesHistoryEvents: speciesHistoryEventResults,
                Phylogeny: phylogenyResult,
                GenomeStructure: genomeStructureResult,
                PhenotypeExpression: phenotypeExpressionResult,
                MetabolicEfficiencyEffect: metabolicEfficiencyEffectResult,
                MetabolicSelectionDiagnostics: metabolicSelectionDiagnosticsResult,
                IsExtinct: state.Population.Count == 0,
                BoomBustDiagnostics: boomBustDiagnosticsResult,
                ThermalRegulationDiagnostics: thermalRegulationDiagnosticsResult,
                BodySizeDiagnostics: bodySizeDiagnosticsResult,
                LocomotionDiagnostics: locomotionDiagnosticsResult,
                FeedingSpecializationDiagnostics: feedingSpecializationDiagnosticsResult,
                MorphologyDiagnostics: morphologyDiagnosticsResult,
                MorphologyDivergence: morphologyDivergenceResult
            );
        return new Snapshot(stepResult, morphologyDivergence, metabolicEfficiencyEffectStatistics, metabolicSelectionDiagnostics, thermalRegulationDiagnostics, bodySizeDiagnostics, locomotionDiagnostics, feedingSpecializationDiagnostics, morphologyStatistics);
    }

    internal static SimulationStepResult BuildFast(SimulationState state, int cycle, int births, int deaths, FeedingResult feedingResult,
        int migrations, int localMovements, CarcassSystem carcassSystem, SpeciesDetectionSystem speciesDetectionSystem, SimulationConfig config)
    {

        // ============================================================
        // RESULTADO MÍNIMO
        // ============================================================
        //
        // El runner solo necesita Population/Births/Deaths/Cycle en
        // ciclos intermedios. Los diagnósticos completos se calculan
        // en C1600 por la ruta normal.
        //

        double averageGeneration =
            state.Population.Count > 0
                ?
                state.Population.Average(
                    organism =>
                        organism.Generation
                )
                :
                0;


        SimulationMetabolicCohortStepResult
            emptyCohort =
                new(
                    Name:
                        "Fast",
                    Count:
                        0,
                    Beneficial:
                        0,
                    Detrimental:
                        0,
                    Neutral:
                        0,
                    AverageModifier:
                        0,
                    AverageCostMultiplier:
                        1,
                    P10Modifier:
                        0,
                    P50Modifier:
                        0,
                    P90Modifier:
                        0
                );


        return new SimulationStepResult(
            Cycle:
                cycle,
            Population:
                state.Population.Count,
            Births:
                births,
            Deaths:
                deaths,
            HuntingKills:
                feedingResult.HuntingKills,
            HuntingAttempts:
                feedingResult.HuntingAttempts,
            ScavengingActions:
                feedingResult.ScavengingActions,
            GrazingActions:
                feedingResult.GrazingActions,
            CarcassBiomass:
                carcassSystem.GetTotalBiomass(),
            HuntingEnergySpent:
                feedingResult.HuntingEnergySpent,
            Migrations:
                migrations,
            LocalMovements:
                localMovements,
            AverageGeneration:
                averageGeneration,
            SpeciesDetectionRan:
                cycle
                %
                config.SpeciesDetectionInterval
                ==
                0,
            PendingSpeciesCandidates:
                speciesDetectionSystem.PendingCandidateCount,
            Regions:
                Array.Empty<SimulationRegionStepResult>(),
            Species:
                Array.Empty<SimulationSpeciesStepResult>(),
            MigrationRoutes:
                Array.Empty<SimulationMigrationRouteStepResult>(),
            LocalMovementRoutes:
                Array.Empty<SimulationPatchMovementRouteStepResult>(),
            RegionConnections:
                Array.Empty<SimulationRegionConnectionStepResult>(),
            PatchConnections:
                Array.Empty<SimulationPatchConnectionStepResult>(),
            SpeciesHistory:
                Array.Empty<SimulationSpeciesHistoryStepResult>(),
            SpeciesHistoryEvents:
                Array.Empty<SimulationSpeciesHistoryEventStepResult>(),
            Phylogeny:
                new SimulationPhylogenyStepResult(
                    CurrentCycle:
                        cycle,
                    MaximumDepth:
                        0,
                    RootSpeciesIds:
                        Array.Empty<int>(),
                    Nodes:
                        Array.Empty<SimulationPhylogenyNodeStepResult>(),
                    Edges:
                        Array.Empty<SimulationPhylogenyEdgeStepResult>()
                ),
            GenomeStructure:
                new SimulationGenomeStructureStepResult(
                    LivingPopulation:
                        state.Population.Count,
                    GenomesWithStructuralLoci:
                        0,
                    TotalStructuralLoci:
                        0,
                    ActiveStructuralLoci:
                        0,
                    InactiveStructuralLoci:
                        0,
                    UniqueFamilies:
                        0,
                    AverageLociPerGenome:
                        0,
                    MaximumLociInGenome:
                        0,
                    Families:
                        Array.Empty<SimulationGenomeFamilyStepResult>()
                ),
            PhenotypeExpression:
                new SimulationPhenotypeExpressionStepResult(
                    LivingPopulation:
                        state.Population.Count,
                    ExpressedGenomes:
                        0,
                    Channels:
                        Array.Empty<SimulationPhenotypeChannelStepResult>()
                ),
            MetabolicEfficiencyEffect:
                new SimulationMetabolicEfficiencyEffectStepResult(
                    LivingPopulation:
                        state.Population.Count,
                    BeneficialOrganisms:
                        0,
                    DetrimentalOrganisms:
                        0,
                    NeutralOrganisms:
                        state.Population.Count,
                    AverageModifier:
                        0,
                    AverageCostMultiplier:
                        1,
                    MinimumCostMultiplier:
                        1,
                    MaximumCostMultiplier:
                        1,
                    AverageEnergyCostDeltaFraction:
                        0
                ),
            MetabolicSelectionDiagnostics:
                new SimulationMetabolicSelectionDiagnosticsStepResult(
                    Population:
                        state.Population.Count,
                    EffectiveParents:
                        0,
                    Overall:
                        emptyCohort,
                    Parents:
                        emptyCohort,
                    Regions:
                        Array.Empty<SimulationMetabolicRegionStepResult>()
                ),
            IsExtinct:
                state.Population.Count
                ==
                0
        );
    }
}
