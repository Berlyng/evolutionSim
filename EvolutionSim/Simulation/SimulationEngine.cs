using EvolutionSim.Ecology;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Output;
using EvolutionSim.Statistics;
using EvolutionSim.World;
using EvolutionSim.Simulation.Telemetry;

namespace EvolutionSim.Simulation;

public sealed class SimulationEngine
{
    private readonly SimulationConfig _config;
    private readonly SimulationState _state;
    private readonly SimulationSystems _systems;
    private readonly ISimulationOutput _output;
    private readonly SpeciesHistoryTracker _speciesHistoryTracker;
    private readonly DemographicTelemetry _demography = new();
    private readonly StepTelemetry _telemetry;
    private readonly ReproductionTelemetry _reproductionTelemetry;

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
        _output = output;

        _speciesHistoryTracker =
            new SpeciesHistoryTracker();
        _telemetry = new StepTelemetry(_speciesHistoryTracker);
        _reproductionTelemetry = new ReproductionTelemetry(systems);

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

            var (reproductiveEligibilityByRegion, reproductiveCandidatesByPatch, reproductiveCandidateIdsByRegion) =
                _reproductionTelemetry.CaptureCandidates(state, cycle, reproductionThreshold);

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

            var (successfulMatingStatistics, immigrantReproductiveStatistics, birthsByRegion, successfulParentsByRegion) =
                _reproductionTelemetry.CaptureBirths(state, newborns, cycle, reproductiveCandidateIdsByRegion);

            // ========================================================
            // 10. DESCENDENCIA
            // ========================================================

            state.Population.AddRange(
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

            var deathsByRegion = DemographicTelemetry.CountDeaths(state);

            // ========================================================
            // 12. REMOVER MUERTOS
            // ========================================================

            state.Population =
                state.Population
                    .Where(
                        organism =>
                            organism.IsAlive
                    )
                    .ToList();


            // ========================================================
            // 13. MUERTES DEL CICLO
            // ========================================================

            int deaths =
                populationAtStart
                +
                births
                -
                state.Population.Count;

            var (boomBustDiagnostics, boomBustDiagnosticsResult) =
                _demography.CaptureDemography(state, cycle, births, deaths, plantResourceStatistics, birthsByRegion, deathsByRegion);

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
                state.DetectedSpecies =
                    speciesDetectionSystem.Detect(
                        state.Population,
                        cycle
                    );

                _speciesHistoryTracker.RecordDetection(
                    cycle:
                        cycle,
                    detectedSpecies:
                        state.DetectedSpecies,
                    simulationExtinct:
                        state.Population.Count == 0
                );


                _output.WriteLine(
                    $"[DETECTOR] Ciclo {cycle} | " +
                    $"Especies: {state.DetectedSpecies.Count} | " +
                    $"Candidatos: {speciesDetectionSystem.PendingCandidateCount}"
                );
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

            (stepResult,
                var morphologyDivergence,
                var metabolicEfficiencyEffectStatistics,
                var metabolicSelectionDiagnostics,
                var thermalRegulationDiagnostics,
                var bodySizeDiagnostics,
                var locomotionDiagnostics,
                var feedingSpecializationDiagnostics,
                var morphologyStatistics) =
                _telemetry.Build(state, cycle, births, deaths, feedingResult, migrations, localMovements,
                    carcassSystem, speciesDetectionSystem,
                    speciesDetectionInterval, migrationSystem, patchMovementSystem, birthsByRegion, deathsByRegion, boomBustDiagnosticsResult);

            // ========================================================
            // 15. CONSOLA
            // ========================================================

            if (
                cycle % 10 == 0
            )
            {
                double averageGeneration =
                    stepResult.AverageGeneration;


                _output.WriteLine(
                    $"Ciclo: {cycle} | " +
                    $"Poblacion: {state.Population.Count} | " +
                    $"Nacimientos: {births} | " +
                    $"Muertes: {deaths} | " +
                    $"Caza: {feedingResult.HuntingKills}/{feedingResult.HuntingAttempts} | " +
                    $"Carroñeo: {feedingResult.ScavengingActions} | " +
                    $"Pastoreo: {feedingResult.GrazingActions} | " +
                    $"Cadaveres: {carcassSystem.GetTotalBiomass():F0} | " +
                    $"CostoCaza: {feedingResult.HuntingEnergySpent:F0} | " +
                    $"Migraciones: {migrations} | " +
                    $"MovLocal: {localMovements} | " +
                    $"Generacion: {averageGeneration:F1}"
                );


                _output.WriteLine(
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
                    _output.WriteLine(
                        $"      {boomBustRegion.RegionName,-18} | " +
                        $"Cap: {boomBustRegion.PlantCapacityFraction:P1} | " +
                        $"Bio/ind: {boomBustRegion.PlantBiomassPerCapita:F2} | " +
                        $"Cons/Regen: {boomBustRegion.ConsumptionToRegrowthRatio:F2} | " +
                        $"SinNac: {boomBustRegion.NoBirthStreak} | " +
                        $"ScarcityRun: {boomBustRegion.CurrentScarcityRecoveryDuration} | " +
                        $"Episodes: {boomBustRegion.ScarcityEpisodeCount}"
                    );
                }


                _output.WriteLine(
                    $"   Efecto metabolico activo | " +
                    $"ModAvg: {metabolicEfficiencyEffectStatistics.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                    $"CostMultAvg: {metabolicEfficiencyEffectStatistics.AverageCostMultiplier:F4} | " +
                    $"Benef: {metabolicEfficiencyEffectStatistics.BeneficialOrganisms} | " +
                    $"Perjud: {metabolicEfficiencyEffectStatistics.DetrimentalOrganisms} | " +
                    $"Neutros: {metabolicEfficiencyEffectStatistics.NeutralOrganisms} | " +
                    $"RangoMult: {metabolicEfficiencyEffectStatistics.MinimumCostMultiplier:F4}-{metabolicEfficiencyEffectStatistics.MaximumCostMultiplier:F4}"
                );


                _output.WriteLine(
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
                    _output.WriteLine(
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


                _output.WriteLine(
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
                    _output.WriteLine(
                        $"      {thermalRegion.RegionName,-18} | " +
                        $"Living: {thermalRegion.Living.Count,5} | " +
                        $"LAvg: {thermalRegion.Living.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                        $"PAvg: {thermalRegion.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                        $"Mult: {thermalRegion.Living.AverageStressMultiplier:F4} | " +
                        $"Fit: {thermalRegion.Living.AverageThermalFitness:F3} | " +
                        $"Stress: {thermalRegion.Living.AverageThermalStress:F3}"
                    );
                }


                _output.WriteLine(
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
                    _output.WriteLine(
                        $"      {bodySizeRegion.RegionName,-18} | " +
                        $"Living: {bodySizeRegion.Living.Count,5} | " +
                        $"LAvg: {bodySizeRegion.Living.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                        $"PAvg: {bodySizeRegion.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                        $"CapMult: {bodySizeRegion.Living.AverageEnergyCapacityMultiplier:F4} | " +
                        $"GenSize: {bodySizeRegion.Living.AverageGeneticSize:F3} | " +
                        $"MaxE: {bodySizeRegion.Living.AverageMaxEnergy:F1}"
                    );
                }


                _output.WriteLine(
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
                    _output.WriteLine(
                        $"      {locomotionRegion.RegionName,-18} | " +
                        $"Living: {locomotionRegion.Living.Count,5} | " +
                        $"LAvg: {locomotionRegion.Living.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                        $"PAvg: {locomotionRegion.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                        $"ActMult: {locomotionRegion.Living.AverageActivityCostMultiplier:F4} | " +
                        $"BaseAct: {locomotionRegion.Living.AverageBaseActivityCost:F3} | " +
                        $"Act: {locomotionRegion.Living.AverageActivityCost:F3}"
                    );
                }


                _output.WriteLine(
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
                    _output.WriteLine(
                        $"      {feedingRegion.RegionName,-18} | " +
                        $"Living: {feedingRegion.Living.Count,5} | " +
                        $"LAvg: {feedingRegion.Living.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                        $"PAvg: {feedingRegion.Parents.AverageModifier:+0.0000;-0.0000;0.0000} | " +
                        $"EnergyMult: {feedingRegion.Living.AveragePlantEnergyMultiplier:F4} | " +
                        $"PlantDig: {feedingRegion.Living.AveragePlantDigestionEfficiency:F3} | " +
                        $"Assim: {feedingRegion.Living.AverageEffectivePlantEnergyAssimilation:F3}"
                    );
                }


                _output.WriteLine(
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
                    _output.WriteLine(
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
                    _output.WriteLine(
                        $"      {morphologyRegion.RegionName,-18} | " +
                        $"Pop: {morphologyRegion.Population,5} | " +
                        $"BodyScale: {morphologyRegion.AverageBodyScale:F3} | " +
                        $"StructMag: {morphologyRegion.AverageStructuralExpressionMagnitude:F4}"
                    );
                }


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
                        _output.WriteLine(
                            $"   {region.Name,-16} | " +
                            $"Temp: {region.Temperature,5:F1} C | " +
                            $"Pop: {0,6} | " +
                            $"Nac: {birthsByRegion[region.Id],4} | " +
                            $"Muert: {deathsByRegion[region.Id],4} | " +
                            $"Plantas: {region.TotalPlantBiomass,8:F0} | " +
                            $"Carne: {carcassSystem.GetRegionalBiomass(state.World, region.Id),7:F0}"
                        );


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


                    _output.WriteLine(
                        $"   {region.Name,-16} | " +
                        $"Temp: {region.Temperature,5:F1} C | " +
                        $"Pop: {regionalPopulation.Count,6} | " +
                        $"Nac: {birthsByRegion[region.Id],4} | " +
                        $"Muert: {deathsByRegion[region.Id],4} | " +
                        $"Plantas: {region.TotalPlantBiomass,8:F0} | " +
                        $"Carne: {carcassSystem.GetRegionalBiomass(state.World, region.Id),7:F0} | " +
                        $"OptTemp: {averageOptimalTemperature,5:F2} | " +
                        $"OptStd: {optimalTemperatureStdDev,4:F2} | " +
                        $"Tol: {averageThermalTolerance,4:F2} | " +
                        $"TolStd: {thermalToleranceStdDev,4:F2} | " +
                        $"Stress: {averageThermalStress,5:F2} | " +
                        $"Speed: {averageSpeed,4:F2} | " +
                        $"Size: {averageSize,4:F2} | " +
                        $"Met: {averageMetabolism,4:F2} | " +
                        $"Meat: {averageMeatAdaptation,4:F2} | " +
                        $"MeatMax: {maximumMeatAdaptation,4:F2} | " +
                        $"Pred: {averagePredatoryDrive,4:F2} | " +
                        $"PredMax: {maximumPredatoryDrive,4:F2} | " +
                        $"Explore: {averageExplorationDrive,4:F2} | " +
                        $"ExploreMax: {maximumExplorationDrive,4:F2} | " +
                        $"Meat10+: {meatAdaptedCount,4} | " +
                        $"Pred10+: {predatoryCount,4} | " +
                        $"Explore20+: {explorerCount,4} | " +
                        $"Risk: {averageRiskTolerance,4:F2} | " +
                        $"Scav: {averageScavengingDrive,4:F2} | " +
                        $"MateSel: {averageMateSelectivity,4:F2}"
                    );
                }


                // ====================================================
                // BALANCE VEGETAL POR REGIÓN
                // ====================================================

                _output.WriteLine();

                _output.WriteLine(
                    "   Balance vegetal:"
                );


                foreach (
                    PlantResourceRegionStatistics plantStats
                    in plantResourceStatistics
                )
                {
                    string consumeRegrowthText =
                        double.IsPositiveInfinity(
                            plantStats.ConsumptionToRegrowthRatio
                        )

                            ?

                            "INF"

                            :

                            plantStats
                                .ConsumptionToRegrowthRatio
                                .ToString(
                                    "F2"
                                );


                    _output.WriteLine(
                        $"      {plantStats.RegionName,-16} | " +
                        $"Inicio: {plantStats.StartBiomass,7:F0} | " +
                        $"Regen: +{plantStats.Regrowth,6:F0} | " +
                        $"PreFeed: {plantStats.PreFeedingBiomass,7:F0} | " +
                        $"Consumido: {plantStats.ConsumedBiomass,7:F0} | " +
                        $"Final: {plantStats.EndBiomass,7:F0} | " +
                        $"Cap: {plantStats.EndCapacityFraction,6:P1} | " +
                        $"Bio/ind: {plantStats.EndBiomassPerCapita,6:F2} | " +
                        $"Cons/Regen: {consumeRegrowthText}"
                    );


                    _output.WriteLine(
                        $"         Reservas -> " +
                        $"Raices: {plantStats.RootBiomass,7:F0}/" +
                        $"{plantStats.RootCapacity,7:F0} " +
                        $"({plantStats.RootCapacityFraction:P1}) | " +
                        $"Semillas: {plantStats.SeedBank,7:F0}/" +
                        $"{plantStats.SeedBankCapacity,7:F0} " +
                        $"({plantStats.SeedBankCapacityFraction:P1})"
                    );
                }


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

                _output.WriteLine();

                _output.WriteLine(
                    "   Elegibilidad reproductiva:"
                );


                foreach (
                    Region eligibilityRegion
                    in state.World.Regions
                )
                {
                    var eligibility =
                        reproductiveEligibilityByRegion[
                            eligibilityRegion.Id
                        ];


                    _output.WriteLine(
                        $"      {eligibilityRegion.Name,-16} | " +
                        $"Vivos: {eligibility.Alive,5} | " +
                        $"Adultos: {eligibility.Adults,5} | " +
                        $"EnergyOK: {eligibility.EnergyReady,5} | " +
                        $"CooldownOK: {eligibility.CooldownReady,5} | " +
                        $"Candidatos: {eligibility.Candidates,5} | " +
                        $"Energia media: {eligibility.AverageEnergy,6:F1} | " +
                        $"Max media: {eligibility.AverageMaxEnergy,6:F1}"
                    );


                    string patchCandidateSummary =
                        string.Join(
                            " | ",

                            eligibilityRegion.Patches
                                .Select(
                                    patch =>
                                        $"{patch.Name}: " +
                                        reproductiveCandidatesByPatch[
                                            eligibilityRegion.Id
                                        ][
                                            patch.Id
                                        ]
                                )
                        );


                    _output.WriteLine(
                        $"         Candidatos por patch -> " +
                        patchCandidateSummary
                    );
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

                _output.WriteLine();

                _output.WriteLine(
                    "   Reproductores efectivos:"
                );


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


                    _output.WriteLine(
                        $"      {reproductiveRegion.Name,-16} | " +
                        $"Nac: {birthsByRegion[reproductiveRegion.Id],4} | " +
                        $"Padres: {successfulParents.Count,4} | " +
                        $"OptTemp padres: {parentAverageOptimalTemperature,5:F2} | " +
                        $"FitTerm padres: {parentAverageThermalFitness:F3}"
                    );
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

                _output.WriteLine();

                _output.WriteLine(
                    "   Parejas reproductivas reales:"
                );


                foreach (
                    Region matingRegion
                    in state.World.Regions
                )
                {
                    SuccessfulMatingRegionStatistics? matingStats =
                        successfulMatingStatistics
                            .FirstOrDefault(
                                stats =>
                                    stats.RegionId
                                    ==
                                    matingRegion.Id
                            );


                    if (
                        matingStats is null
                        ||
                        matingStats.ResolvedPairCount == 0
                    )
                    {
                        _output.WriteLine(
                            $"      {matingRegion.Name,-16} | " +
                            $"Parejas:    0 | " +
                            $"GenDist avg/max: 0.000/0.000 | " +
                            $"EcoSim avg/min: 0.000/0.000 | " +
                            $"MateAccept avg/min: 0.000/0.000 | " +
                            $"Eco<.70:   0 | Accept<.50:   0"
                        );

                        continue;
                    }


                    _output.WriteLine(
                        $"      {matingRegion.Name,-16} | " +
                        $"Parejas: {matingStats.ResolvedPairCount,4} | " +
                        $"GenDist avg/max: " +
                        $"{matingStats.AverageGeneticDistance:F3}/" +
                        $"{matingStats.MaximumGeneticDistance:F3} | " +
                        $"EcoSim avg/min: " +
                        $"{matingStats.AverageEcologicalSimilarity:F3}/" +
                        $"{matingStats.MinimumEcologicalSimilarity:F3} | " +
                        $"MateAccept avg/min: " +
                        $"{matingStats.AverageMateAcceptance:F3}/" +
                        $"{matingStats.MinimumMateAcceptance:F3} | " +
                        $"Eco<.70: {matingStats.LowEcologicalSimilarityPairs,3} | " +
                        $"Accept<.50: {matingStats.LowMateAcceptancePairs,3}"
                    );


                    _output.WriteLine(
                        $"         Delta OptTemp avg/max: " +
                        $"{matingStats.AverageOptimalTemperatureDifference:F2}/" +
                        $"{matingStats.MaximumOptimalTemperatureDifference:F2} C | " +
                        $"No resueltas: {matingStats.UnresolvedBirthCount}"
                    );
                }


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

                _output.WriteLine();

                _output.WriteLine(
                    "   Exito reproductivo de inmigrantes:"
                );


                foreach (
                    Region immigrantRegion
                    in state.World.Regions
                )
                {
                    ImmigrantReproductiveRegionStatistics? immigrantStats =
                        immigrantReproductiveStatistics
                            .FirstOrDefault(
                                stats =>
                                    stats.RegionId
                                    ==
                                    immigrantRegion.Id
                            );


                    if (
                        immigrantStats is null
                    )
                    {
                        continue;
                    }


                    _output.WriteLine(
                        $"      {immigrantRegion.Name,-16} | " +
                        $"Inm vivos: {immigrantStats.TrackedImmigrantsAlive,4} | " +
                        $"Cand inm: {immigrantStats.TrackedImmigrantCandidates,4} | " +
                        $"Padres inm: {immigrantStats.UniqueImmigrantParents,3} | " +
                        $"Nac c/inm: {immigrantStats.BirthsWithImmigrantParent,3} | " +
                        $"RR: {immigrantStats.ResidentResidentBirths,3} | " +
                        $"RxI: {immigrantStats.ResidentImmigrantBirths,3} | " +
                        $"IxI: {immigrantStats.ImmigrantImmigrantBirths,3}"
                    );


                    _output.WriteLine(
                        $"         Llegaron ciclo: {immigrantStats.SameCycleArrivals,3} | " +
                        $"Cand nuevos: {immigrantStats.SameCycleImmigrantCandidates,3} | " +
                        $"Padres nuevos: {immigrantStats.SameCycleImmigrantParents,3} | " +
                        $"OptTemp padres inm/res: " +
                        $"{immigrantStats.AverageImmigrantParentOptimalTemperature:F2}/" +
                        $"{immigrantStats.AverageResidentParentOptimalTemperature:F2} | " +
                        $"No resueltas: {immigrantStats.UnresolvedBirths}"
                    );


                    if (
                        immigrantStats.ParentOrigins.Count == 0
                    )
                    {
                        _output.WriteLine(
                            "         Origen padres inmigrantes -> ninguno"
                        );
                    }
                    else
                    {
                        string originSummary =
                            string.Join(
                                " | ",
                                immigrantStats.ParentOrigins
                                    .Select(
                                        origin =>
                                            $"{origin.OriginRegionName}: " +
                                            $"Padres {origin.UniqueParentCount}, " +
                                            $"Nac {origin.BirthsInvolvingOrigin}"
                                    )
                            );


                        _output.WriteLine(
                            $"         Origen padres inmigrantes -> {originSummary}"
                        );
                    }
                }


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


                _output.WriteLine();

                _output.WriteLine(
                    "   Migraciones por ruta:"
                );


                if (
                    migrationRoutes.Count == 0
                )
                {
                    _output.WriteLine(
                        "      Ninguna migracion exitosa en este ciclo."
                    );
                }
                else
                {
                    foreach (
                        MigrationRouteStatistics route
                        in migrationRoutes
                    )
                    {
                        _output.WriteLine(
                            $"      {route.OriginRegionName} -> " +
                            $"{route.DestinationRegionName}: " +
                            $"{route.Count,4} | " +
                            $"FitTerm media: {route.AverageThermalFitness:F3}"
                        );
                    }
                }


                // ====================================================
                // INMIGRACIÓN RECIBIDA POR REGIÓN
                // ====================================================
                //
                // Esto nos permite detectar rápidamente si una región
                // pequeña está siendo recolonizada desde afuera.
                //

                _output.WriteLine(
                    "   Inmigracion recibida:"
                );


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


                    _output.WriteLine(
                        $"      {destinationRegion.Name,-16} | " +
                        $"Inmigrantes: {incomingCount,4} | " +
                        $"FitTerm media: {incomingThermalFitness:F3}"
                    );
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
                        string patchSummary =
                            string.Join(
                                " | ",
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


                                        double localTemperature =
                                     patch.GetLocalTemperature(
                                         patchRegion.Temperature
                                     );


                                        return
                                            $"{patch.Name}: " +
                                            $"Pop {count}, " +
                                            $"Temp {localTemperature:F1}C, " +
                                            $"Plant {patch.Plants.Biomass:F0}, " +
                                            $"ED {patch.Plants.EnergyDensity:F2}, " +
                                            $"Tough {patch.Plants.Toughness:F2}, " +
                                            $"Meat {carcassSystem.GetPatchBiomass(patch.Id):F0}";
                                    }
                                )
                            );


                        _output.WriteLine(
                            $"      Patches [{patchRegion.Name}] -> " +
                            patchSummary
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
                        _output.WriteLine();

                        _output.WriteLine(
                            "   Divergencia genetica regional:"
                        );


                        foreach (
                            RegionalGeneticDistance regionalDistance
                            in regionalDistances
                        )
                        {
                            _output.WriteLine(
                                $"      {regionalDistance.RegionAName} <-> " +
                                $"{regionalDistance.RegionBName}: " +
                                $"{regionalDistance.Distance:F3}"
                            );
                        }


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
                            _output.WriteLine();

                            _output.WriteLine(
                                "   Aislamiento reproductivo regional:"
                            );


                            foreach (
                                RegionalReproductiveIsolation isolation
                                in regionalIsolation
                            )
                            {
                                _output.WriteLine(
                                    $"      {isolation.RegionAName} <-> " +
                                    $"{isolation.RegionBName} | " +
                                    $"GenDist: {isolation.GeneticDistance:F3} | " +
                                    $"GenCompat: {isolation.GeneticCompatibility:F3} | " +
                                    $"EcoSim: {isolation.EcologicalSimilarity:F3} | " +
                                    $"MateSel: {isolation.PairMateSelectivity:F3} | " +
                                    $"EcoPref: {isolation.EcologicalPreference:F3} | " +
                                    $"MateAccept: {isolation.MateAcceptance:F3}"
                                );
                            }
                        }
                    }
                }


                if (
                    morphologyDivergence
                    is not null
                )
                {
                    _output.WriteLine();


                    _output.WriteLine(
                        $"   Divergencia morfologica regional [Ciclo {cycle}]:"
                    );


                    foreach (
                        MorphologyDivergenceComparison comparison
                        in morphologyDivergence.RegionalComparisons
                    )
                    {
                        PrintMorphologyDivergenceComparison(
                            comparison
                        );
                    }


                    if (
                        morphologyDivergence.SpeciesAssignment
                        is not null
                    )
                    {
                        SpeciesMorphologyAssignmentDiagnostics assignment =
                            morphologyDivergence.SpeciesAssignment;


                        _output.WriteLine();


                        _output.WriteLine(
                            $"   Asignacion morfologica por especie | " +
                            $"Asignados: {assignment.AssignedPopulation}/{assignment.Population} | " +
                            $"Capacidad oficial: {assignment.OfficialSpeciesPopulationSum} | " +
                            $"CapOK: {assignment.CapacitiesMatchPopulation} | " +
                            $"NearestMatch: {assignment.DirectNearestAssignmentFraction:P1} | " +
                            $"GenDist asignada: {assignment.MeanAssignedGeneticDistance:F3}"
                        );
                    }


                    if (
                        morphologyDivergence.SpeciesComparisons.Count
                        >
                        0
                    )
                    {
                        _output.WriteLine();


                        _output.WriteLine(
                            $"   Divergencia morfologica entre especies [Ciclo {cycle}]:"
                        );


                        foreach (
                            MorphologyDivergenceComparison comparison
                            in morphologyDivergence.SpeciesComparisons
                        )
                        {
                            PrintMorphologyDivergenceComparison(
                                comparison
                            );
                        }
                    }
                }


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
                    _output.WriteLine();


                    _output.WriteLine(
                        $"   Especies confirmadas: {state.DetectedSpecies.Count} | " +
                        $"Candidatos: {speciesDetectionSystem.PendingCandidateCount}"
                    );


                    foreach (
                        SpeciesCluster species
                        in state.DetectedSpecies
                    )
                    {
                        string parent =
                            species.ParentSpeciesId
                            is null

                                ?

                                "S-"

                                :

                                $"S{species.ParentSpeciesId}";


                        Genome centroid =
                            species.Centroid;


                        _output.WriteLine(
                            $"      S{species.SpeciesId} | " +
                            $"Pop: {species.Population,6} | " +
                            $"Parent: {parent,-3} | " +
                            $"Desde: {species.FirstDetectedCycle,4} | " +
                            $"Dist: {species.AverageDistanceToCentroid:F3} | " +
                            $"Speed: {centroid.Speed:F2} | " +
                            $"Size: {centroid.Size:F2} | " +
                            $"Met: {centroid.Metabolism:F2} | " +
                            $"OptTemp: {centroid.OptimalTemperature:F2} | " +
                            $"Tol: {centroid.ThermalTolerance:F2} | " +
                            $"Meat: {centroid.MeatAdaptation:F2} | " +
                            $"Pred: {centroid.PredatoryDrive:F2} | " +
                            $"Scav: {centroid.ScavengingDrive:F2} | " +
                            $"Explore: {centroid.ExplorationDrive:F2} | " +
                            $"Risk: {centroid.RiskTolerance:F2} | " +
                            $"MateSel: {centroid.MateSelectivity:F2}"
                        );
                    }
                }


                _output.WriteLine();
            }


            // ========================================================
            // EXTINCIÓN
            // ========================================================

            if (
                state.Population.Count == 0
            )
            {
                _output.WriteLine(
                    $"EXTINCION TOTAL EN EL CICLO {cycle}"
                );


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

        state.Population.AddRange(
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

        state.Population =
            state.Population
                .Where(
                    organism =>
                        organism.IsAlive
                )
                .ToList();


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
            state.DetectedSpecies =
                speciesDetectionSystem.Detect(
                    state.Population,
                    cycle
                );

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

        return StepTelemetry.BuildFast(state, cycle, births, deaths, feedingResult, migrations, localMovements, carcassSystem, speciesDetectionSystem, config);
    }


    private void PrintMorphologyDivergenceComparison(
        MorphologyDivergenceComparison comparison)
    {
        _output.WriteLine(
            $"      {comparison.GroupAName} <-> {comparison.GroupBName} | " +
            $"Pop: {comparison.GroupAPopulation}/{comparison.GroupBPopulation} | " +
            $"StdEffectDist: {comparison.StandardizedEffectDistance:F3}"
        );


        foreach (
            MorphologyDimensionDivergence dimension
            in comparison.Dimensions
        )
        {
            _output.WriteLine(
                $"         {dimension.Name,-20} | " +
                $"A: {dimension.AverageA:+0.0000;-0.0000;0.0000} | " +
                $"B: {dimension.AverageB:+0.0000;-0.0000;0.0000} | " +
                $"Delta: {dimension.Delta:F4} | " +
                $"PopStd: {dimension.PopulationStandardDeviation:F4} | " +
                $"ZDelta: {dimension.ZDelta:F3} | " +
                $"Contrib: {dimension.ContributionPercent,6:F2} %"
            );
        }
    }
}
