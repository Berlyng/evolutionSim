using EvolutionSim.Ecology;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Output;
using EvolutionSim.Statistics;
using EvolutionSim.Statistics.Projections;
using EvolutionSim.World;

namespace EvolutionSim.Simulation;

public sealed class SimulationEngine
{
    private readonly SimulationConfig _config;
    private readonly SimulationState _state;
    private readonly SimulationSystems _systems;
    private readonly SimulationPresenter _presenter;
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

    public SimulationState State =>
        _state;

    public bool CanStep =>
        _state.CurrentCycle < _config.Cycles
        &&
        _state.Population.Count > 0;

    public SimulationEngine(
        SimulationConfig config,
        SimulationState state,
        SimulationSystems systems,
        ISimulationOutput output)
    {
        _config = config;
        _state = state;
        _systems = systems;
        _presenter = new SimulationPresenter(output);

        _speciesHistoryTracker =
            new SpeciesHistoryTracker();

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

        // La especie ancestral ya fue detectada por SimulationFactory
        // antes de construir el motor.
        _speciesHistoryTracker.RecordDetection(
            cycle:
                state.CurrentCycle,
            detectedSpecies:
                state.DetectedSpecies,
            simulationExtinct:
                state.Population.Count == 0
        );
    }

    public SimulationStepResult? Step()
    {
        if (!CanStep)
        {
            return null;
        }

        SimulationConfig config =
            _config;


        using IDisposable metabolicPhenotypeEcologyScope =
            PhenotypeEcologyContext
                .PushMetabolicEfficiencyCoupling(
                    config
                        .MetabolicEfficiencyEcologicalCoupling
                );


        using IDisposable thermalPhenotypeEcologyScope =
            PhenotypeEcologyContext
                .PushThermalRegulationCoupling(
                    config
                        .ThermalRegulationEcologicalCoupling
                );


        using IDisposable bodySizePhenotypeEcologyScope =
            PhenotypeEcologyContext
                .PushBodySizeCoupling(
                    config
                        .BodySizeEcologicalCoupling
                );


        using IDisposable locomotionPhenotypeEcologyScope =
            PhenotypeEcologyContext
                .PushLocomotionCoupling(
                    config
                        .LocomotionEcologicalCoupling
                );


        using IDisposable feedingSpecializationPhenotypeEcologyScope =
            PhenotypeEcologyContext
                .PushFeedingSpecializationCoupling(
                    config
                        .FeedingSpecializationEcologicalCoupling
                );


        SimulationState state =
            _state;

        int cycles =
            config.Cycles;

        double energyPerFoodUnit =
            config.EnergyPerFoodUnit;

        double reproductionThreshold =
            config.ReproductionThreshold;

        double reproductionCostPerParent =
            config.ReproductionCostPerParent;

        double childInitialEnergy =
            config.ChildInitialEnergy;

        int speciesDetectionInterval =
            config.SpeciesDetectionInterval;

        ClimateSystem climateSystem =
            _systems.ClimateSystem;

        RegionalGeneticDivergenceCalculator regionalGeneticDivergenceCalculator =
            _systems.RegionalGeneticDivergenceCalculator;

        RegionalReproductiveIsolationCalculator regionalReproductiveIsolationCalculator =
            _systems.RegionalReproductiveIsolationCalculator;

        SuccessfulMatingStatisticsCalculator successfulMatingStatisticsCalculator =
            _systems.SuccessfulMatingStatisticsCalculator;

        ImmigrantReproductiveSuccessCalculator immigrantReproductiveSuccessCalculator =
            _systems.ImmigrantReproductiveSuccessCalculator;

        SexualReproductionSystem reproductionSystem =
            _systems.ReproductionSystem;

        SpeciesDetectionSystem speciesDetectionSystem =
            _systems.SpeciesDetectionSystem;

        CarcassSystem carcassSystem =
            _systems.CarcassSystem;

        FeedingSystem feedingSystem =
            _systems.FeedingSystem;

        MigrationSystem migrationSystem =
            _systems.MigrationSystem;

        PatchMovementSystem patchMovementSystem =
            _systems.PatchMovementSystem;

        PlantResourceCycleTracker plantResourceCycleTracker =
            _systems.PlantResourceCycleTracker;

        RegionalTraitVariationCalculator regionalTraitVariationCalculator =
            _systems.RegionalTraitVariationCalculator;

        RegionalTraitVariationPrinter regionalTraitVariationPrinter =
            _systems.RegionalTraitVariationPrinter;

        GeneticDistanceBreakdownCalculator geneticDistanceBreakdownCalculator =
            _systems.GeneticDistanceBreakdownCalculator;

        GeneticDistanceBreakdownPrinter geneticDistanceBreakdownPrinter =
            _systems.GeneticDistanceBreakdownPrinter;

        int cycleToRun =
            state.CurrentCycle + 1;

        SimulationStepResult? stepResult =
            null;

        for (
            int cycle = cycleToRun;
            cycle <= cycleToRun;
            cycle++
        )
        {
            state.AdvanceTo(
                cycle
            );

            int populationAtStart =
                state.Population.Count;


            // ========================================================
            // 1. CLIMA
            // ========================================================

            climateSystem.AdvanceCycle(
                state.World,
                cycle
            );


            // ========================================================
            // 2. PLANTAS
            // ========================================================

            // Snapshot pasivo antes de la regeneración.
            // No modifica el estado ni consume Random.
            plantResourceCycleTracker.CaptureBeforeGrowth(
                state.World
            );


            state.World.AdvanceCycle();


            // Snapshot inmediatamente después de Grow() y antes
            // de cualquier consumo vegetal del ciclo.
            plantResourceCycleTracker.CaptureAfterGrowth(
                state.World
            );


            // ========================================================
            // 3. CADÁVERES
            // ========================================================

            carcassSystem.AdvanceCycle(
                state.World
            );


            // ========================================================
            // 4. ALIMENTACIÓN
            // ========================================================
            //
            // EXPERIMENTO CONTROLADO:
            //
            // Los organismos que siguen vivos al inicio del ciclo
            // tienen una oportunidad de alimentarse con los recursos
            // disponibles después de la regeneración vegetal.
            //
            // No se modifica cuánto comen, cuánto obtienen de energía
            // ni ninguna probabilidad. Solo cambia el orden temporal.
            //

            FeedingResult feedingResult =
                feedingSystem.Feed(
                    state.Population,
                    state.World,
                    energyPerFoodUnit
                );


            // ========================================================
            // 5. ENERGÍA Y ENVEJECIMIENTO
            // ========================================================

            foreach (
                Organism organism
                in state.Population
            )
            {
                if (
                    !organism.IsAlive
                )
                {
                    continue;
                }


                Region region =
                    state.World.GetRegion(
                        organism.RegionId
                    );


                Patch patch =
                    state.World.GetPatch(
                        organism.PatchId
                    );


                double localTemperature =
                    patch.GetLocalTemperature(
                        region.Temperature
                    );


                organism.ConsumeEnergy(
                    localTemperature
                );
            }


            // ========================================================
            // 6. MUERTES NATURALES
            // ========================================================

            foreach (
                Organism organism
                in state.Population
            )
            {
                if (
                    organism.IsAlive
                )
                {
                    continue;
                }


                carcassSystem.RegisterDeath(
                    organism
                );
            }


            //
            // El balance vegetal se calcula después de la alimentación
            // y después de determinar los sobrevivientes del ciclo.
            // La biomasa vegetal no cambia durante estos dos últimos
            // pasos; esto mantiene Bio/ind asociado a la población viva.
            //
            List<PlantResourceRegionStatistics>
                plantResourceStatistics =
                    plantResourceCycleTracker.CalculateAfterFeeding(
                        state.Population,
                        state.World
                    );


            // ========================================================
            // 7. MOVIMIENTO LOCAL ENTRE PATCHES
            // ========================================================

            int localMovements =
                patchMovementSystem.Move(
                    state.Population,
                    state.World
                );


            // ========================================================
            // 8. MIGRACIÓN ENTRE REGIONES
            // ========================================================

            int migrations =
                migrationSystem.Migrate(
                    state.Population,
                    state.World
                );


            // ========================================================
            // FAST EXPERIMENT MODE
            // ========================================================
            //
            // En corridas experimentales, los ciclos intermedios
            // conservan TODA la biología pero omiten los diagnósticos
            // costosos. El último ciclo sigue por la ruta completa para
            // producir las métricas finales del experimento.
            //
            // No consume Random adicional.
            // No altera reproducción, muerte ni detección de especies.
            //
            if (
                config.FastExperimentMode
                &&
                cycle
                <
                cycles
            )
            {
                stepResult =
                    RunFastExperimentTail(
                        cycle:
                            cycle,
                        populationAtStart:
                            populationAtStart,
                        feedingResult:
                            feedingResult,
                        migrations:
                            migrations,
                        localMovements:
                            localMovements,
                        reproductionSystem:
                            reproductionSystem,
                        carcassSystem:
                            carcassSystem,
                        speciesDetectionSystem:
                            speciesDetectionSystem
                    );


                continue;
            }


            // ========================================================
            // DIAGNÓSTICO: SEGUIMIENTO INDIVIDUAL DE INMIGRANTES
            // ========================================================
            //
            // Registramos los IDs que REALMENTE migraron en este ciclo.
            // No consume Random ni cambia ninguna decisión de migración.
            // El estado persiste para detectar si un inmigrante logra
            // reproducirse varios ciclos después de haber llegado.
            //

            immigrantReproductiveSuccessCalculator.RegisterMigrations(
                cycle,
                migrationSystem.LastMigrationEvents
            );


            // ========================================================
            // DIAGNÓSTICO: ELEGIBILIDAD REPRODUCTIVA
            // ========================================================
            //
            // Se calcula EXACTAMENTE después de migración y antes de
            // reproducción. Por tanto, representa el estado que ve
            // SexualReproductionSystem al construir sus candidatos.
            //
            // No consume Random ni modifica ningún organismo.
            //
            // Funnel por región:
            //
            // - Vivos
            // - Adultos
            // - Energía >= reproductionThreshold
            // - Adultos con cooldown listo
            // - Candidatos reales = energía suficiente + CanReproduce
            //
            // También contamos los candidatos reales por patch para
            // detectar si existen candidatos en la región pero están
            // demasiado fragmentados para formar parejas locales.
            //

            Dictionary<int,
                (
                    int Alive,
                    int Adults,
                    int EnergyReady,
                    int CooldownReady,
                    int Candidates,
                    double AverageEnergy,
                    double AverageMaxEnergy
                )> reproductiveEligibilityByRegion =
                    new();


            Dictionary<int, Dictionary<int, int>>
                reproductiveCandidatesByPatch =
                    new();


            Dictionary<int, HashSet<Guid>>
                reproductiveCandidateIdsByRegion =
                    state.World.Regions
                        .ToDictionary(
                            region =>
                                region.Id,

                            region =>
                                new HashSet<Guid>()
                        );


            foreach (
                Region diagnosticRegion
                in state.World.Regions
            )
            {
                List<Organism> livingRegionalOrganisms =
                    state.Population
                        .Where(
                            organism =>
                                organism.IsAlive
                                &&
                                organism.RegionId
                                ==
                                diagnosticRegion.Id
                        )
                        .ToList();


                int adultCount =
                    0;

                int energyReadyCount =
                    0;

                int cooldownReadyCount =
                    0;

                int candidateCount =
                    0;


                Dictionary<int, int> patchCandidateCounts =
                    diagnosticRegion.Patches
                        .ToDictionary(
                            patch =>
                                patch.Id,

                            patch =>
                                0
                        );


                foreach (
                    Organism diagnosticOrganism
                    in livingRegionalOrganisms
                )
                {
                    Patch diagnosticPatch =
                        state.World.GetPatch(
                            diagnosticOrganism.PatchId
                        );


                    double diagnosticLocalTemperature =
                        diagnosticPatch.GetLocalTemperature(
                            diagnosticRegion.Temperature
                        );


                    bool isAdult =
                        diagnosticOrganism.Age
                        >=
                        diagnosticOrganism.ReproductiveAge;


                    bool hasEnoughEnergy =
                        diagnosticOrganism.Energy
                        >=
                        reproductionThreshold;


                    double thermalFitness =
                        diagnosticOrganism.GetThermalFitness(
                            diagnosticLocalTemperature
                        );


                    int effectiveCooldown =
                        (int)Math.Ceiling(
                            diagnosticOrganism.ReproductionCooldown
                            /
                            thermalFitness
                        );


                    int cyclesSinceLastReproduction =
                        diagnosticOrganism.Age
                        -
                        diagnosticOrganism.LastReproductionAge;


                    bool isCooldownReady =
                        isAdult
                        &&
                        cyclesSinceLastReproduction
                        >=
                        effectiveCooldown;


                    //
                    // Usamos CanReproduce() para el conteo final de
                    // candidatos, de modo que el diagnóstico permanezca
                    // alineado con la lógica real del organismo.
                    //

                    bool isRealCandidate =
                        hasEnoughEnergy
                        &&
                        diagnosticOrganism.CanReproduce(
                            diagnosticLocalTemperature
                        );


                    if (
                        isAdult
                    )
                    {
                        adultCount++;
                    }


                    if (
                        hasEnoughEnergy
                    )
                    {
                        energyReadyCount++;
                    }


                    if (
                        isCooldownReady
                    )
                    {
                        cooldownReadyCount++;
                    }


                    if (
                        isRealCandidate
                    )
                    {
                        candidateCount++;


                        reproductiveCandidateIdsByRegion[
                            diagnosticRegion.Id
                        ].Add(
                            diagnosticOrganism.Id
                        );


                        if (
                            patchCandidateCounts.ContainsKey(
                                diagnosticOrganism.PatchId
                            )
                        )
                        {
                            patchCandidateCounts[
                                diagnosticOrganism.PatchId
                            ]++;
                        }
                    }
                }


                double averageEnergy =
                    livingRegionalOrganisms.Count > 0

                        ?

                        livingRegionalOrganisms.Average(
                            organism =>
                                organism.Energy
                        )

                        :

                        0;


                double averageMaxEnergy =
                    livingRegionalOrganisms.Count > 0

                        ?

                        livingRegionalOrganisms.Average(
                            organism =>
                                organism.MaxEnergy
                        )

                        :

                        0;


                reproductiveEligibilityByRegion[
                    diagnosticRegion.Id
                ] =
                (
                    Alive:
                        livingRegionalOrganisms.Count,

                    Adults:
                        adultCount,

                    EnergyReady:
                        energyReadyCount,

                    CooldownReady:
                        cooldownReadyCount,

                    Candidates:
                        candidateCount,

                    AverageEnergy:
                        averageEnergy,

                    AverageMaxEnergy:
                        averageMaxEnergy
                );


                reproductiveCandidatesByPatch[
                    diagnosticRegion.Id
                ] =
                    patchCandidateCounts;
            }


            // ========================================================
            // 9. REPRODUCCIÓN
            // ========================================================

            List<Organism> newborns =
                reproductionSystem.Reproduce(
                    state.Population,
                    state.World,
                    reproductionThreshold,
                    reproductionCostPerParent,
                    childInitialEnergy
                );


            int births =
                newborns.Count;


            // ========================================================
            // DIAGNÓSTICO: PAREJAS REPRODUCTIVAS REALES
            // ========================================================
            //
            // Cada recién nacido conserva ParentAId y ParentBId.
            // Reconstruimos exactamente la pareja que produjo cada hijo
            // y calculamos sus métricas SIN consumir Random y SIN
            // modificar ninguna regla de reproducción.
            //

            List<SuccessfulMatingRegionStatistics>
                successfulMatingStatistics =
                    successfulMatingStatisticsCalculator.Calculate(
                        newborns,
                        state.Population,
                        state.World
                    );


            // ========================================================
            // DIAGNÓSTICO: ÉXITO REPRODUCTIVO DE INMIGRANTES
            // ========================================================
            //
            // Clasifica cada nacimiento según el historial real de
            // migración de sus padres:
            //
            // - residente x residente
            // - residente x inmigrante
            // - inmigrante x inmigrante
            //
            // También mide candidatos y padres inmigrantes, incluyendo
            // los que llegaron en ESTE mismo ciclo.
            //

            List<ImmigrantReproductiveRegionStatistics>
                immigrantReproductiveStatistics =
                    immigrantReproductiveSuccessCalculator.Calculate(
                        cycle,
                        newborns,
                        state.Population,
                        state.World,
                        reproductiveCandidateIdsByRegion
                    );


            // ========================================================
            // DIAGNÓSTICO: NACIMIENTOS POR REGIÓN
            // ========================================================
            //
            // Este bloque NO modifica la simulación.
            // Solamente cuenta en qué región nació cada descendiente
            // durante el ciclo actual.
            //

            Dictionary<int, int> birthsByRegion =
                state.World.Regions
                    .ToDictionary(
                        region =>
                            region.Id,

                        region =>
                            0
                    );


            foreach (
                Organism newborn
                in newborns
            )
            {
                birthsByRegion[
                    newborn.RegionId
                ]++;
            }


            // ========================================================
            // DIAGNÓSTICO: PADRES QUE REALMENTE SE REPRODUJERON
            // ========================================================
            //
            // Cada recién nacido ya conserva ParentAId y ParentBId.
            // Por eso podemos identificar a los organismos que
            // efectivamente produjeron descendencia sin tocar
            // SexualReproductionSystem ni consumir números aleatorios.
            //

            HashSet<Guid> successfulParentIds =
                newborns
                    .SelectMany(
                        newborn =>
                            new Guid?[]
                            {
                                newborn.ParentAId,
                                newborn.ParentBId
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


            Dictionary<int, List<Organism>>
                successfulParentsByRegion =
                    state.World.Regions
                        .ToDictionary(
                            region =>
                                region.Id,

                            region =>
                                state.Population
                                    .Where(
                                        organism =>
                                            organism.RegionId
                                            ==
                                            region.Id
                                            &&
                                            successfulParentIds.Contains(
                                                organism.Id
                                            )
                                    )
                                    .ToList()
                        );


            // ========================================================
            // 10. DESCENDENCIA
            // ========================================================

            state.AddNewborns(
                newborns
            );


            // ========================================================
            // 11. MUERTES RESTANTES
            // ========================================================

            foreach (
                Organism organism
                in state.Population
            )
            {
                if (
                    organism.IsAlive
                )
                {
                    continue;
                }


                carcassSystem.RegisterDeath(
                    organism
                );
            }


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


            // ========================================================
            // 12. REMOVER MUERTOS
            // ========================================================

            state.ReplacePopulation(
                state.Population
                    .Where(
                        organism =>
                            organism.IsAlive
                    )
                    .ToList());


            // ========================================================
            // 13. MUERTES DEL CICLO
            // ========================================================

            int deaths =
                populationAtStart
                +
                births
                -
                state.Population.Count;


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
                    PopulationStatisticsMapper.MapBoomBustDiagnostics(
                        boomBustDiagnostics
                    );


            // ========================================================
            // 14. ESPECIES
            // ========================================================

            if (
                cycle
                %
                speciesDetectionInterval
                ==
                0
            )
            {
                state.ReplaceDetectedSpecies(
                    speciesDetectionSystem.Detect(
                        state.Population,
                        cycle
                    ));

                _speciesHistoryTracker.RecordDetection(
                    cycle:
                        cycle,
                    detectedSpecies:
                        state.DetectedSpecies,
                    simulationExtinct:
                        state.Population.Count == 0
                );


                _presenter.Detector(cycle, state.DetectedSpecies.Count, speciesDetectionSystem.PendingCandidateCount);
            }


            if (
                state.Population.Count == 0
                &&
                cycle % speciesDetectionInterval != 0
            )
            {
                _speciesHistoryTracker.RecordSimulationExtinction(
                    cycle
                );
            }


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


            GenomeStructuralStatistics
                genomeStructuralStatistics =
                    _genomeStructuralStatisticsCalculator
                        .Calculate(
                            state.Population
                        );


            SimulationGenomeStructureStepResult
                genomeStructureResult =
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


            PhenotypeExpressionStatistics
                phenotypeExpressionStatistics =
                    _phenotypeExpressionStatisticsCalculator
                        .Calculate(
                            state.Population
                        );


            SimulationPhenotypeExpressionStepResult
                phenotypeExpressionResult =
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


            MetabolicEfficiencyEffectStatistics
                metabolicEfficiencyEffectStatistics =
                    _metabolicEfficiencyEffectStatisticsCalculator
                        .Calculate(
                            state.Population
                        );


            SimulationMetabolicEfficiencyEffectStepResult
                metabolicEfficiencyEffectResult =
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


            SimulationMetabolicSelectionDiagnosticsStepResult
                metabolicSelectionDiagnosticsResult =
                    new(
                        Population:
                            metabolicSelectionDiagnostics
                                .Population,
                        EffectiveParents:
                            metabolicSelectionDiagnostics
                                .EffectiveParents,
                        Overall:
                            CohortStatisticsMapper.MapCohort(
                                metabolicSelectionDiagnostics
                                    .Overall
                            ),
                        Parents:
                            CohortStatisticsMapper.MapCohort(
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
                                                CohortStatisticsMapper.MapCohort(
                                                    region.Living
                                                ),
                                            Parents:
                                                CohortStatisticsMapper.MapCohort(
                                                    region.Parents
                                                )
                                        )
                                )
                                .ToList()
                    );


            ThermalRegulationSelectionDiagnostics
                thermalRegulationDiagnostics =
                    _thermalRegulationSelectionDiagnosticsCalculator
                        .Calculate(
                            state.World,
                            state.Population,
                            effectiveParents
                        );


            SimulationThermalRegulationDiagnosticsStepResult
                thermalRegulationDiagnosticsResult =
                    new(
                        Population:
                            thermalRegulationDiagnostics
                                .Population,

                        EffectiveParents:
                            thermalRegulationDiagnostics
                                .EffectiveParents,

                        Overall:
                            CohortStatisticsMapper.MapThermalRegulationCohort(
                                thermalRegulationDiagnostics
                                    .Overall
                            ),

                        Parents:
                            CohortStatisticsMapper.MapThermalRegulationCohort(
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
                                                CohortStatisticsMapper.MapThermalRegulationCohort(
                                                    region.Living
                                                ),

                                            Parents:
                                                CohortStatisticsMapper.MapThermalRegulationCohort(
                                                    region.Parents
                                                )
                                        )
                                )
                                .ToList()
                    );


            BodySizeSelectionDiagnostics
                bodySizeDiagnostics =
                    _bodySizeSelectionDiagnosticsCalculator
                        .Calculate(
                            state.World,
                            state.Population,
                            effectiveParents
                        );


            SimulationBodySizeDiagnosticsStepResult
                bodySizeDiagnosticsResult =
                    new(
                        Population:
                            bodySizeDiagnostics
                                .Population,

                        EffectiveParents:
                            bodySizeDiagnostics
                                .EffectiveParents,

                        Overall:
                            CohortStatisticsMapper.MapBodySizeCohort(
                                bodySizeDiagnostics
                                    .Overall
                            ),

                        Parents:
                            CohortStatisticsMapper.MapBodySizeCohort(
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
                                                CohortStatisticsMapper.MapBodySizeCohort(
                                                    region.Living
                                                ),

                                            Parents:
                                                CohortStatisticsMapper.MapBodySizeCohort(
                                                    region.Parents
                                                )
                                        )
                                )
                                .ToList()
                    );


            LocomotionSelectionDiagnostics
                locomotionDiagnostics =
                    _locomotionSelectionDiagnosticsCalculator
                        .Calculate(
                            state.World,
                            state.Population,
                            effectiveParents
                        );


            SimulationLocomotionDiagnosticsStepResult
                locomotionDiagnosticsResult =
                    new(
                        Population:
                            locomotionDiagnostics
                                .Population,

                        EffectiveParents:
                            locomotionDiagnostics
                                .EffectiveParents,

                        Overall:
                            CohortStatisticsMapper.MapLocomotionCohort(
                                locomotionDiagnostics
                                    .Overall
                            ),

                        Parents:
                            CohortStatisticsMapper.MapLocomotionCohort(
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
                                                CohortStatisticsMapper.MapLocomotionCohort(
                                                    region.Living
                                                ),

                                            Parents:
                                                CohortStatisticsMapper.MapLocomotionCohort(
                                                    region.Parents
                                                )
                                        )
                                )
                                .ToList()
                    );


            FeedingSpecializationSelectionDiagnostics
                feedingSpecializationDiagnostics =
                    _feedingSpecializationSelectionDiagnosticsCalculator
                        .Calculate(
                            state.World,
                            state.Population,
                            effectiveParents
                        );


            SimulationFeedingSpecializationDiagnosticsStepResult
                feedingSpecializationDiagnosticsResult =
                    new(
                        Population:
                            feedingSpecializationDiagnostics
                                .Population,

                        EffectiveParents:
                            feedingSpecializationDiagnostics
                                .EffectiveParents,

                        Overall:
                            CohortStatisticsMapper.MapFeedingSpecializationCohort(
                                feedingSpecializationDiagnostics
                                    .Overall
                            ),

                        Parents:
                            CohortStatisticsMapper.MapFeedingSpecializationCohort(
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
                                                CohortStatisticsMapper.MapFeedingSpecializationCohort(
                                                    region.Living
                                                ),

                                            Parents:
                                                CohortStatisticsMapper.MapFeedingSpecializationCohort(
                                                    region.Parents
                                                )
                                        )
                                )
                                .ToList()
                    );


            MorphologyStatistics
                morphologyStatistics =
                    _morphologyStatisticsCalculator
                        .Calculate(
                            state.World,
                            state.Population
                        );


            SimulationMorphologyDiagnosticsStepResult
                morphologyDiagnosticsResult =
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


            SimulationMorphologyDivergenceStepResult?
                morphologyDivergenceResult =
                    morphologyDivergence
                    is null

                        ?

                        null

                        :

                        MapMorphologyDivergence(
                            morphologyDivergence
                        );


            stepResult =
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


            // ========================================================
            // 15. CONSOLA
            // ========================================================

            if (
                cycle % 10 == 0
            )
            {
                _presenter.Summary(stepResult, state.Population.Count, carcassSystem.GetTotalBiomass());


                _presenter.Write(boomBustDiagnostics);


                _presenter.Write(metabolicEfficiencyEffectStatistics);


                _presenter.Write(metabolicSelectionDiagnostics);


                _presenter.Write(thermalRegulationDiagnostics);


                _presenter.Write(bodySizeDiagnostics);


                _presenter.Write(locomotionDiagnostics);


                _presenter.Write(feedingSpecializationDiagnostics);


                _presenter.Write(morphologyStatistics);


                // ====================================================
                // REGIONES
                // ====================================================

                foreach (
                    Region region
                    in state.World.Regions
                )
                {
                    List<Organism> regionalPopulation =
                        state.Population
                            .Where(
                                organism =>
                                    organism.RegionId
                                    ==
                                    region.Id
                            )
                            .ToList();


                    if (
                        regionalPopulation.Count == 0
                    )
                    {
                        _presenter.EmptyRegion(region, birthsByRegion[region.Id], deathsByRegion[region.Id], carcassSystem.GetRegionalBiomass(state.World, region.Id));


                        continue;
                    }


                    double averageOptimalTemperature =
                        regionalPopulation.Average(
                            organism =>
                                organism.OptimalTemperature
                        );


                    double averageThermalTolerance =
                        regionalPopulation.Average(
                            organism =>
                                organism.ThermalTolerance
                        );


                    double optimalTemperatureStdDev =
                        Math.Sqrt(
                            regionalPopulation.Average(
                                organism =>
                                    Math.Pow(
                                        organism.OptimalTemperature
                                        -
                                        averageOptimalTemperature,
                                        2
                                    )
                            )
                        );


                    double thermalToleranceStdDev =
                        Math.Sqrt(
                            regionalPopulation.Average(
                                organism =>
                                    Math.Pow(
                                        organism.ThermalTolerance
                                        -
                                        averageThermalTolerance,
                                        2
                                    )
                            )
                        );


                    double averageThermalStress =
                        regionalPopulation.Average(
                            organism =>
                            {
                                Patch organismPatch =
                                    state.World.GetPatch(
                                        organism.PatchId
                                    );


                                double localTemperature =
                                    organismPatch.GetLocalTemperature(
                                        region.Temperature
                                    );


                                return organism.GetThermalStress(
                                    localTemperature
                                );
                            }
                        );


                    double averageSpeed =
                        regionalPopulation.Average(
                            organism =>
                                organism.Speed
                        );


                    double averageSize =
                        regionalPopulation.Average(
                            organism =>
                                organism.Size
                        );


                    double averageMetabolism =
                        regionalPopulation.Average(
                            organism =>
                                organism.Metabolism
                        );


                    double averageMeatAdaptation =
                        regionalPopulation.Average(
                            organism =>
                                organism.MeatAdaptation
                        );


                    double maximumMeatAdaptation =
                        regionalPopulation.Max(
                            organism =>
                                organism.MeatAdaptation
                        );


                    double averagePredatoryDrive =
                        regionalPopulation.Average(
                            organism =>
                                organism.PredatoryDrive
                        );


                    double maximumPredatoryDrive =
                        regionalPopulation.Max(
                            organism =>
                                organism.PredatoryDrive
                        );


                    double averageExplorationDrive =
                        regionalPopulation.Average(
                            organism =>
                                organism.ExplorationDrive
                        );


                    double maximumExplorationDrive =
                        regionalPopulation.Max(
                            organism =>
                                organism.ExplorationDrive
                        );


                    double averageRiskTolerance =
                        regionalPopulation.Average(
                            organism =>
                                organism.RiskTolerance
                        );


                    double averageScavengingDrive =
                        regionalPopulation.Average(
                            organism =>
                                organism.ScavengingDrive
                        );


                    double averageMateSelectivity =
                        regionalPopulation.Average(
                            organism =>
                                organism.MateSelectivity
                        );


                    int meatAdaptedCount =
                        regionalPopulation.Count(
                            organism =>
                                organism.MeatAdaptation
                                >=
                                0.10
                        );


                    int predatoryCount =
                        regionalPopulation.Count(
                            organism =>
                                organism.PredatoryDrive
                                >=
                                0.10
                        );


                    int explorerCount =
                        regionalPopulation.Count(
                            organism =>
                                organism.ExplorationDrive
                                >=
                                0.20
                        );


                    _presenter.RegionSummary(region, birthsByRegion[region.Id], deathsByRegion[region.Id], carcassSystem.GetRegionalBiomass(state.World, region.Id),
                        regionalPopulation.Count, new SimulationPresenter.RegionTraits(
                            averageOptimalTemperature,
                            averageThermalTolerance,
                            optimalTemperatureStdDev,
                            thermalToleranceStdDev,
                            averageThermalStress,
                            averageSpeed,
                            averageSize,
                            averageMetabolism,
                            averageMeatAdaptation,
                            maximumMeatAdaptation,
                            averagePredatoryDrive,
                            maximumPredatoryDrive,
                            averageExplorationDrive,
                            maximumExplorationDrive,
                            averageRiskTolerance,
                            averageScavengingDrive,
                            averageMateSelectivity,
                            meatAdaptedCount,
                            predatoryCount,
                            explorerCount));
                }


                // ====================================================
                // BALANCE VEGETAL POR REGIÓN
                // ====================================================

                _presenter.Plants(plantResourceStatistics);


                // ====================================================
                // ELEGIBILIDAD REPRODUCTIVA POR REGIÓN
                // ====================================================
                //
                // Este diagnóstico representa el estado inmediatamente
                // anterior a la reproducción del ciclo.
                //
                // EnergyOK cuenta organismos vivos con energía >= al
                // threshold, independientemente de su edad.
                //
                // CooldownOK cuenta únicamente adultos cuyo cooldown
                // efectivo ya estaba listo.
                //
                // Candidatos aplica exactamente:
                // Energy >= threshold && CanReproduce(localTemperature).
                //

                _presenter.EligibilityHeader();

                foreach (
                    Region eligibilityRegion
                    in state.World.Regions
                )
                {
                    var eligibility =
                        reproductiveEligibilityByRegion[
                            eligibilityRegion.Id
                        ];


                    _presenter.Eligibility(eligibilityRegion, eligibility, reproductiveCandidatesByPatch);
                }


                // ====================================================
                // REPRODUCTORES EFECTIVOS POR REGIÓN
                // ====================================================
                //
                // Aquí no contamos candidatos potenciales.
                // Contamos únicamente padres que realmente produjeron
                // al menos un descendiente durante ESTE ciclo.
                //
                // FitTerm media se calcula usando el microclima del
                // patch donde se encontraba cada padre.
                //

                _presenter.ParentsHeader();


                foreach (
                    Region reproductiveRegion
                    in state.World.Regions
                )
                {
                    List<Organism> successfulParents =
                        successfulParentsByRegion[
                            reproductiveRegion.Id
                        ];


                    double parentAverageOptimalTemperature =
                        successfulParents.Count > 0

                            ?

                            successfulParents.Average(
                                organism =>
                                    organism.OptimalTemperature
                            )

                            :

                            0;


                    double parentAverageThermalFitness =
                        successfulParents.Count > 0

                            ?

                            successfulParents.Average(
                                organism =>
                                {
                                    Patch parentPatch =
                                        state.World.GetPatch(
                                            organism.PatchId
                                        );


                                    double parentLocalTemperature =
                                        parentPatch.GetLocalTemperature(
                                            reproductiveRegion.Temperature
                                        );


                                    return organism.GetThermalFitness(
                                        parentLocalTemperature
                                    );
                                }
                            )

                            :

                            0;


                    _presenter.Parents(reproductiveRegion.Name, birthsByRegion[reproductiveRegion.Id], successfulParents.Count,
                        parentAverageOptimalTemperature, parentAverageThermalFitness);
                }


                // ====================================================
                // PAREJAS REPRODUCTIVAS REALES
                // ====================================================
                //
                // Estos valores describen únicamente parejas que
                // realmente produjeron descendencia durante el ciclo.
                //
                // EcoSim < 0.70 y MateAccept < 0.50 NO son reglas del
                // modelo. Son cortes diagnósticos para detectar cruces
                // entre organismos ecológicamente muy distintos.
                //

                _presenter.MatingHeader();

                _presenter.Mating(state.World.Regions, successfulMatingStatistics);


                // ====================================================
                // ÉXITO REPRODUCTIVO DE INMIGRANTES
                // ====================================================
                //
                // Un organismo se considera inmigrante si su migración
                // interregional más reciente terminó en su región actual.
                // Sus descendientes NO se marcan automáticamente como
                // inmigrantes: aquí medimos flujo génico directo causado
                // por individuos que realmente cruzaron entre regiones.
                //

                _presenter.ImmigrantsHeader();

                _presenter.Immigrants(state.World.Regions, immigrantReproductiveStatistics);


                // ====================================================
                // MIGRACIONES POR RUTA
                // ====================================================
                //
                // Diagnóstico únicamente.
                //
                // Muestra las migraciones exitosas ocurridas durante
                // ESTE ciclo y la fitness térmica media que tenían los
                // inmigrantes respecto a la región de destino.
                //

                IReadOnlyList<MigrationRouteStatistics>
                    migrationRoutes =
                        migrationSystem.LastMigrationRoutes;


                _presenter.Routes(migrationRoutes);


                // ====================================================
                // INMIGRACIÓN RECIBIDA POR REGIÓN
                // ====================================================
                //
                // Esto nos permite detectar rápidamente si una región
                // pequeña está siendo recolonizada desde afuera.
                //

                _presenter.IncomingHeader();


                foreach (
                    Region destinationRegion
                    in state.World.Regions
                )
                {
                    List<MigrationRouteStatistics> incomingRoutes =
                        migrationRoutes
                            .Where(
                                route =>
                                    route.DestinationRegionId
                                    ==
                                    destinationRegion.Id
                            )
                            .ToList();


                    int incomingCount =
                        incomingRoutes.Sum(
                            route =>
                                route.Count
                        );


                    double incomingThermalFitness =
                        incomingCount > 0

                            ?

                            incomingRoutes.Sum(
                                route =>
                                    route.AverageThermalFitness
                                    *
                                    route.Count
                            )
                            /
                            incomingCount

                            :

                            0;


                    _presenter.Incoming(destinationRegion.Name, incomingCount, incomingThermalFitness);
                }


                // ====================================================
                // PATCHES
                // ====================================================

                if (
                    cycle % 50 == 0
                )
                {
                    foreach (
                        Region patchRegion
                        in state.World.Regions
                    )
                    {
                        _presenter.Patches(patchRegion,
                                patchRegion.Patches.Select(
                                    patch =>
                                    {
                                        int count =
                                            state.Population.Count(
                                                organism =>
                                                    organism.RegionId
                                                    ==
                                                    patchRegion.Id
                                                    &&
                                                    organism.PatchId
                                                    ==
                                                    patch.Id
                                            );


                                        double localTemperature = patch.GetLocalTemperature(patchRegion.Temperature);


                                        return SimulationPresenter.FormatPatch(
                                            patch, count, localTemperature, carcassSystem.GetPatchBiomass(patch.Id));
                                    }
                                )
                            );
                    }
                }


                // ====================================================
                // VARIACIÓN DE LOS 11 RASGOS POR REGIÓN
                // ====================================================
                //
                // Diagnóstico pasivo. Se imprime cada 100 ciclos y
                // también en el ciclo final. No consume Random.
                //
                if (
                    cycle % 100 == 0
                    ||
                    cycle == cycles
                )
                {
                    IReadOnlyList<RegionalTraitVariationReport>
                        traitVariationReports =
                            regionalTraitVariationCalculator.Calculate(
                                state.Population,
                                state.World.Regions
                            );


                    regionalTraitVariationPrinter.Print(
                        cycle,
                        traitVariationReports
                    );


                    IReadOnlyList<RegionalGeneticDistanceBreakdown>
                        geneticDistanceBreakdownReports =
                            geneticDistanceBreakdownCalculator.Calculate(
                                state.Population,
                                state.World.Regions
                            );


                    geneticDistanceBreakdownPrinter.PrintRegional(
                        cycle,
                        geneticDistanceBreakdownReports
                    );


                    IReadOnlyList<SpeciesGeneticDistanceBreakdown>
                        speciesGeneticDistanceBreakdownReports =
                            geneticDistanceBreakdownCalculator.CalculateSpecies(
                                state.Population,
                                state.DetectedSpecies
                            );


                    geneticDistanceBreakdownPrinter.PrintSpecies(
                        cycle,
                        speciesGeneticDistanceBreakdownReports
                    );
                }


                // ====================================================
                // DIVERGENCIA GENÉTICA ENTRE REGIONES
                // ====================================================

                if (
                    cycle
                    %
                    speciesDetectionInterval
                    ==
                    0
                )
                {
                    List<RegionalGeneticDistance> regionalDistances =
                        regionalGeneticDivergenceCalculator.Calculate(
                            state.Population,
                            state.World
                        );


                    if (
                        regionalDistances.Count > 0
                    )
                    {
                        _presenter.GeneticDistances(regionalDistances);


                        List<RegionalReproductiveIsolation>
                            regionalIsolation =
                                regionalReproductiveIsolationCalculator.Calculate(
                                    state.Population,
                                    state.World
                                );


                        if (
                            regionalIsolation.Count > 0
                        )
                        {
                            _presenter.Isolation(regionalIsolation);
                        }
                    }
                }


                _presenter.Divergence(cycle, morphologyDivergence);


                // ====================================================
                // ESPECIES
                // ====================================================

                if (
                    cycle
                    %
                    speciesDetectionInterval
                    ==
                    0
                )
                {
                    _presenter.BlankLine();


                    _presenter.SpeciesHeader(state.DetectedSpecies.Count, speciesDetectionSystem.PendingCandidateCount);


                    _presenter.Species(state.DetectedSpecies);
                }


                _presenter.BlankLine();
            }


            // ========================================================
            // EXTINCIÓN
            // ========================================================

            if (
                state.Population.Count == 0
            )
            {
                _presenter.Extinction(cycle);


                break;
            }
        }

        return stepResult;
    }

    private SimulationStepResult RunFastExperimentTail(
        int cycle,
        int populationAtStart,
        FeedingResult feedingResult,
        int migrations,
        int localMovements,
        SexualReproductionSystem reproductionSystem,
        CarcassSystem carcassSystem,
        SpeciesDetectionSystem speciesDetectionSystem)
    {
        SimulationConfig config =
            _config;

        SimulationState state =
            _state;


        // ============================================================
        // 9. REPRODUCCIÓN — MISMA LLAMADA DEL MOTOR NORMAL
        // ============================================================

        List<Organism> newborns =
            reproductionSystem.Reproduce(
                state.Population,
                state.World,
                config.ReproductionThreshold,
                config.ReproductionCostPerParent,
                config.ChildInitialEnergy
            );


        int births =
            newborns.Count;


        // ============================================================
        // 10. DESCENDENCIA
        // ============================================================

        state.AddNewborns(
            newborns
        );


        // ============================================================
        // 11. MUERTES RESTANTES
        // ============================================================
        //
        // Deliberadamente preserva el comportamiento del motor normal,
        // incluyendo este segundo recorrido de registro antes de
        // eliminar los muertos.
        //

        foreach (
            Organism organism
            in state.Population
        )
        {
            if (
                organism.IsAlive
            )
            {
                continue;
            }


            carcassSystem.RegisterDeath(
                organism
            );
        }


        // ============================================================
        // 12. REMOVER MUERTOS
        // ============================================================

        state.ReplacePopulation(
            state.Population
                .Where(
                    organism =>
                        organism.IsAlive
                )
                .ToList());


        // ============================================================
        // 13. MUERTES DEL CICLO
        // ============================================================

        int deaths =
            populationAtStart
            +
            births
            -
            state.Population.Count;


        // ============================================================
        // 14. ESPECIES — MISMA FRECUENCIA
        // ============================================================

        if (
            cycle
            %
            config.SpeciesDetectionInterval
            ==
            0
        )
        {
            state.ReplaceDetectedSpecies(
                speciesDetectionSystem.Detect(
                    state.Population,
                    cycle
                ));

            _speciesHistoryTracker.RecordDetection(
                cycle:
                    cycle,
                detectedSpecies:
                    state.DetectedSpecies,
                simulationExtinct:
                    state.Population.Count == 0
            );
        }


        if (
            state.Population.Count == 0
            &&
            cycle % config.SpeciesDetectionInterval != 0
        )
        {
            _speciesHistoryTracker.RecordSimulationExtinction(
                cycle
            );
        }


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



    private static SimulationMorphologyDivergenceStepResult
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
}
