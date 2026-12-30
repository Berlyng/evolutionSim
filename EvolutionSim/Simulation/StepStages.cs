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
        world.AdvanceSimulationCycle();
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
    private static void RegisterDeaths(SimulationState state, CarcassSystem carcassSystem)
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

    internal static (int LocalMovements, int Migrations) Move(
        SimulationState state, PatchMovementSystem patches, MigrationSystem migration)
    {
        int localMovements = patches.Move(state.Population, state.World);
        int migrations = migration.Migrate(state.Population, state.World);
        return (localMovements, migrations);
    }

    // Solo en la ruta completa, después de migrar y antes del coste parental.
    internal static (
        Dictionary<int, (int Alive, int Adults, int EnergyReady, int CooldownReady,
            int Candidates, double AverageEnergy, double AverageMaxEnergy)> Eligibility,
        Dictionary<int, Dictionary<int, int>> CandidatesByPatch,
        Dictionary<int, HashSet<Guid>> CandidateIds)
        CaptureEligibility(SimulationState state, double reproductionThreshold)
    {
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

        return (reproductiveEligibilityByRegion, reproductiveCandidatesByPatch, reproductiveCandidateIdsByRegion);
    }

    internal static (List<Organism> Newborns, int Births) Reproduce(
        SexualReproductionSystem reproductionSystem,
        List<Organism> population,
        Worldd world,
        double reproductionThreshold,
        double reproductionCostPerParent,
        double childInitialEnergy)
    {
        var newborns = reproductionSystem.Reproduce(
            population,
            world,
            reproductionThreshold,
            reproductionCostPerParent,
            childInitialEnergy);

        return (newborns, newborns.Count);
    }

    // Los padres todavía están en la lista original y las crías aún no se incorporaron.
    internal static (
        List<SuccessfulMatingRegionStatistics> Matings,
        List<ImmigrantReproductiveRegionStatistics> Immigrants,
        Dictionary<int, int> Births,
        Dictionary<int, List<Organism>> Parents)
        ObserveParents(SimulationState state, int cycle, List<Organism> newborns,
            Dictionary<int, HashSet<Guid>> reproductiveCandidateIdsByRegion,
            SuccessfulMatingStatisticsCalculator successfulMatingStatisticsCalculator,
            ImmigrantReproductiveSuccessCalculator immigrantReproductiveSuccessCalculator)
    {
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

        return (successfulMatingStatistics, immigrantReproductiveStatistics, birthsByRegion, successfulParentsByRegion);
    }

    internal static int ClosePopulation(SimulationState state, List<Organism> newborns,
        CarcassSystem carcassSystem, int populationAtStart, int births)
    {
        AddNewbornsAndRegisterDeaths(state, newborns, carcassSystem);
        return ReplaceWithSurvivors(state, populationAtStart, births);
    }

    internal static (int Deaths, Dictionary<int, int> ByRegion) ClosePopulationWithRegions(
        SimulationState state, List<Organism> newborns, CarcassSystem carcassSystem,
        int populationAtStart, int births)
    {
        AddNewbornsAndRegisterDeaths(state, newborns, carcassSystem);

        // Las bajas aún conservan su región final antes de filtrar.
        var deathsByRegion = state.World.Regions.ToDictionary(region => region.Id, region => 0);
        foreach (Organism dead in state.Population.Where(organism => !organism.IsAlive))
        {
            if (deathsByRegion.ContainsKey(dead.RegionId))
                deathsByRegion[dead.RegionId]++;
        }

        return (ReplaceWithSurvivors(state, populationAtStart, births), deathsByRegion);
    }

    // Parent observations, when enabled, must finish before the append.
    private static void AddNewbornsAndRegisterDeaths(
        SimulationState state,
        List<Organism> newborns,
        CarcassSystem carcassSystem)
    {
        state.AddNewborns(newborns);

        // Revisit deaths after movement and reproduction, before filtering.
        RegisterDeaths(state, carcassSystem);
    }

    private static int ReplaceWithSurvivors(
        SimulationState state,
        int populationAtStart,
        int births)
    {
        state.ReplacePopulation(
            state.Population
                .Where(organism => organism.IsAlive)
                .ToList());

        return populationAtStart + births - state.Population.Count;
    }

    internal static void UpdateSpecies(SimulationState state, int cycle, int interval,
        SpeciesDetectionSystem detector, SpeciesHistoryTracker history, SimulationPresenter? presenter)
    {
        if (cycle % interval == 0)
        {
            state.ReplaceDetectedSpecies(detector.Detect(state.Population, cycle));
            history.RecordDetection(cycle: cycle, detectedSpecies: state.DetectedSpecies,
                simulationExtinct: state.Population.Count == 0);
            presenter?.Detector(cycle, state.DetectedSpecies.Count, detector.PendingCandidateCount);
        }
        else if (state.Population.Count == 0)
        {
            history.RecordSimulationExtinction(cycle);
        }
    }
}
