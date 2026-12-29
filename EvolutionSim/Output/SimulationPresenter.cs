using EvolutionSim.Ecology;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Simulation;
using EvolutionSim.Statistics;
using EvolutionSim.World;

namespace EvolutionSim.Output;

internal sealed partial class SimulationPresenter(ISimulationOutput output)
{
    internal void Detector(int cycle, int species, int candidates)
    {
        output.WriteLine(
            $"[DETECTOR] Ciclo {cycle} | " +
            $"Especies: {species} | " +
            $"Candidatos: {candidates}"
        );
    }

    internal void Summary(SimulationStepResult result, int population, double biomass)
    {
        output.WriteLine(
            $"Ciclo: {result.Cycle} | " +
            $"Poblacion: {population} | " +
            $"Nacimientos: {result.Births} | " +
            $"Muertes: {result.Deaths} | " +
            $"Caza: {result.HuntingKills}/{result.HuntingAttempts} | " +
            $"Carroñeo: {result.ScavengingActions} | " +
            $"Pastoreo: {result.GrazingActions} | " +
            $"Cadaveres: {biomass:F0} | " +
            $"CostoCaza: {result.HuntingEnergySpent:F0} | " +
            $"Migraciones: {result.Migrations} | " +
            $"MovLocal: {result.LocalMovements} | " +
            $"Generacion: {result.AverageGeneration:F1}"
        );
    }

    internal void BlankLine()
    {
        output.WriteLine();
    }

    internal void Extinction(int cycle)
    {
        output.WriteLine(
            $"EXTINCION TOTAL EN EL CICLO {cycle}"
        );
    }

    internal void GeneticDistances(IReadOnlyList<RegionalGeneticDistance> regionalDistances)
    {
        output.WriteLine();

        output.WriteLine(
            "   Divergencia genetica regional:"
        );

        foreach (
            RegionalGeneticDistance regionalDistance
            in regionalDistances
        )
        {
            output.WriteLine(
                $"      {regionalDistance.RegionAName} <-> " +
                $"{regionalDistance.RegionBName}: " +
                $"{regionalDistance.Distance:F3}"
            );
        }
    }

    internal void Isolation(IReadOnlyList<RegionalReproductiveIsolation> regionalIsolation)
    {
        output.WriteLine();

        output.WriteLine(
            "   Aislamiento reproductivo regional:"
        );

        foreach (
            RegionalReproductiveIsolation isolation
            in regionalIsolation
        )
        {
            output.WriteLine(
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

    internal void Divergence(int cycle, MorphologyDivergenceAnalysis? morphologyDivergence)
    {
        if (
            morphologyDivergence
            is not null
        )
        {
            output.WriteLine();

            output.WriteLine(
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

                output.WriteLine();

                output.WriteLine(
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
                output.WriteLine();

                output.WriteLine(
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
    }

    private void PrintMorphologyDivergenceComparison(
        MorphologyDivergenceComparison comparison)
    {
        output.WriteLine(
            $"      {comparison.GroupAName} <-> {comparison.GroupBName} | " +
            $"Pop: {comparison.GroupAPopulation}/{comparison.GroupBPopulation} | " +
            $"StdEffectDist: {comparison.StandardizedEffectDistance:F3}"
        );

        foreach (
            MorphologyDimensionDivergence dimension
            in comparison.Dimensions
        )
        {
            output.WriteLine(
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

    internal void SpeciesHeader(int species, int candidates)
    {
        output.WriteLine(
            $"   Especies confirmadas: {species} | " +
            $"Candidatos: {candidates}"
        );
    }

    internal void Species(IEnumerable<SpeciesCluster> detectedSpecies)
    {
        foreach (
            SpeciesCluster species
            in detectedSpecies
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

            output.WriteLine(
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
}
