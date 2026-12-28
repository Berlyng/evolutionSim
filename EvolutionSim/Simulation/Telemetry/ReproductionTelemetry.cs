using EvolutionSim.Ecology;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Statistics;
using EvolutionSim.World;

namespace EvolutionSim.Simulation.Telemetry;

internal sealed class ReproductionTelemetry(SimulationSystems systems)
{
    internal (Dictionary<int, (int Alive, int Adults, int EnergyReady, int CooldownReady,
        int Candidates, double AverageEnergy, double AverageMaxEnergy)> Eligibility,
        Dictionary<int, Dictionary<int, int>> ByPatch, Dictionary<int, HashSet<Guid>> CandidateIds)
        CaptureCandidates(SimulationState state, int cycle, double reproductionThreshold)
    {
        var migrationSystem = systems.MigrationSystem;
        var immigrantReproductiveSuccessCalculator = systems.ImmigrantReproductiveSuccessCalculator;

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
        return (reproductiveEligibilityByRegion, reproductiveCandidatesByPatch, reproductiveCandidateIdsByRegion);
    }

    internal (List<SuccessfulMatingRegionStatistics> Mating, List<ImmigrantReproductiveRegionStatistics> Immigrants,
        Dictionary<int, int> Births, Dictionary<int, List<Organism>> Parents)
        CaptureBirths(SimulationState state, List<Organism> newborns, int cycle,
            Dictionary<int, HashSet<Guid>> reproductiveCandidateIdsByRegion)
    {
        var successfulMatingStatisticsCalculator = systems.SuccessfulMatingStatisticsCalculator;
        var immigrantReproductiveSuccessCalculator = systems.ImmigrantReproductiveSuccessCalculator;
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
        return (successfulMatingStatistics, immigrantReproductiveStatistics, birthsByRegion, successfulParentsByRegion);
    }
}
