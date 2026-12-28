using EvolutionSim.Ecology;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Statistics;
using EvolutionSim.World;

namespace EvolutionSim.Simulation.Telemetry;

internal sealed class DemographicTelemetry
{
    private readonly PopulationBoomBustDiagnosticsTracker _tracker = new();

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
                _tracker.Calculate(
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
}
