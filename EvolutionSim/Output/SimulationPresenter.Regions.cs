using EvolutionSim.Ecology;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Simulation;
using EvolutionSim.Statistics;
using EvolutionSim.World;

namespace EvolutionSim.Output;

internal sealed partial class SimulationPresenter
{
    internal readonly record struct RegionTraits(
        double AverageOptimalTemperature,
        double AverageThermalTolerance,
        double OptimalTemperatureStdDev,
        double ThermalToleranceStdDev,
        double AverageThermalStress,
        double AverageSpeed,
        double AverageSize,
        double AverageMetabolism,
        double AverageMeatAdaptation,
        double MaximumMeatAdaptation,
        double AveragePredatoryDrive,
        double MaximumPredatoryDrive,
        double AverageExplorationDrive,
        double MaximumExplorationDrive,
        double AverageRiskTolerance,
        double AverageScavengingDrive,
        double AverageMateSelectivity,
        int MeatAdaptedCount,
        int PredatoryCount,
        int ExplorerCount);

    internal void EmptyRegion(Region region, int births, int deaths, double biomass)
    {
        output.WriteLine(
            $"   {region.Name,-16} | " +
            $"Temp: {region.Temperature,5:F1} C | " +
            $"Pop: {0,6} | " +
            $"Nac: {births,4} | " +
            $"Muert: {deaths,4} | " +
            $"Plantas: {region.TotalPlantBiomass,8:F0} | " +
            $"Carne: {biomass,7:F0}"
        );
    }

    internal void RegionSummary(Region region, int births, int deaths, double biomass,
        int population, RegionTraits traits)
    {
        output.WriteLine(
            $"   {region.Name,-16} | " +
            $"Temp: {region.Temperature,5:F1} C | " +
            $"Pop: {population,6} | " +
            $"Nac: {births,4} | " +
            $"Muert: {deaths,4} | " +
            $"Plantas: {region.TotalPlantBiomass,8:F0} | " +
            $"Carne: {biomass,7:F0} | " +
            $"OptTemp: {traits.AverageOptimalTemperature,5:F2} | " +
            $"OptStd: {traits.OptimalTemperatureStdDev,4:F2} | " +
            $"Tol: {traits.AverageThermalTolerance,4:F2} | " +
            $"TolStd: {traits.ThermalToleranceStdDev,4:F2} | " +
            $"Stress: {traits.AverageThermalStress,5:F2} | " +
            $"Speed: {traits.AverageSpeed,4:F2} | " +
            $"Size: {traits.AverageSize,4:F2} | " +
            $"Met: {traits.AverageMetabolism,4:F2} | " +
            $"Meat: {traits.AverageMeatAdaptation,4:F2} | " +
            $"MeatMax: {traits.MaximumMeatAdaptation,4:F2} | " +
            $"Pred: {traits.AveragePredatoryDrive,4:F2} | " +
            $"PredMax: {traits.MaximumPredatoryDrive,4:F2} | " +
            $"Explore: {traits.AverageExplorationDrive,4:F2} | " +
            $"ExploreMax: {traits.MaximumExplorationDrive,4:F2} | " +
            $"Meat10+: {traits.MeatAdaptedCount,4} | " +
            $"Pred10+: {traits.PredatoryCount,4} | " +
            $"Explore20+: {traits.ExplorerCount,4} | " +
            $"Risk: {traits.AverageRiskTolerance,4:F2} | " +
            $"Scav: {traits.AverageScavengingDrive,4:F2} | " +
            $"MateSel: {traits.AverageMateSelectivity,4:F2}"
        );
    }

    internal void Plants(IEnumerable<PlantResourceRegionStatistics> plantResourceStatistics)
    {
        output.WriteLine();

        output.WriteLine(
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

            output.WriteLine(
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

            output.WriteLine(
                $"         Reservas -> " +
                $"Raices: {plantStats.RootBiomass,7:F0}/" +
                $"{plantStats.RootCapacity,7:F0} " +
                $"({plantStats.RootCapacityFraction:P1}) | " +
                $"Semillas: {plantStats.SeedBank,7:F0}/" +
                $"{plantStats.SeedBankCapacity,7:F0} " +
                $"({plantStats.SeedBankCapacityFraction:P1})"
            );
        }
    }

    internal void EligibilityHeader()
    {
        output.WriteLine();

        output.WriteLine(
            "   Elegibilidad reproductiva:"
        );
    }

    internal void Eligibility(Region eligibilityRegion,
        (int Alive, int Adults, int EnergyReady, int CooldownReady, int Candidates, double AverageEnergy, double AverageMaxEnergy) eligibility,
        Dictionary<int, Dictionary<int, int>> reproductiveCandidatesByPatch)
    {
        output.WriteLine(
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

        output.WriteLine(
            $"         Candidatos por patch -> " +
            patchCandidateSummary
        );
    }

    internal void ParentsHeader()
    {
        output.WriteLine();

        output.WriteLine(
            "   Reproductores efectivos:"
        );
    }

    internal void Parents(string name, int births, int parents,
        double parentAverageOptimalTemperature, double parentAverageThermalFitness)
    {
        output.WriteLine(
            $"      {name,-16} | " +
            $"Nac: {births,4} | " +
            $"Padres: {parents,4} | " +
            $"OptTemp padres: {parentAverageOptimalTemperature,5:F2} | " +
            $"FitTerm padres: {parentAverageThermalFitness:F3}"
        );
    }

    internal void MatingHeader()
    {
        output.WriteLine();

        output.WriteLine(
            "   Parejas reproductivas reales:"
        );
    }

    internal void Mating(IEnumerable<Region> regions, IReadOnlyList<SuccessfulMatingRegionStatistics> successfulMatingStatistics)
    {
        foreach (
            Region matingRegion
            in regions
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
                output.WriteLine(
                    $"      {matingRegion.Name,-16} | " +
                    $"Parejas:    0 | " +
                    $"GenDist avg/max: 0.000/0.000 | " +
                    $"EcoSim avg/min: 0.000/0.000 | " +
                    $"MateAccept avg/min: 0.000/0.000 | " +
                    $"Eco<.70:   0 | Accept<.50:   0"
                );

                continue;
            }

            output.WriteLine(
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

            output.WriteLine(
                $"         Delta OptTemp avg/max: " +
                $"{matingStats.AverageOptimalTemperatureDifference:F2}/" +
                $"{matingStats.MaximumOptimalTemperatureDifference:F2} C | " +
                $"No resueltas: {matingStats.UnresolvedBirthCount}"
            );
        }
    }

    internal void ImmigrantsHeader()
    {
        output.WriteLine();

        output.WriteLine(
            "   Exito reproductivo de inmigrantes:"
        );
    }

    internal void Immigrants(IEnumerable<Region> regions, IReadOnlyList<ImmigrantReproductiveRegionStatistics> immigrantReproductiveStatistics)
    {
        foreach (
            Region immigrantRegion
            in regions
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

            output.WriteLine(
                $"      {immigrantRegion.Name,-16} | " +
                $"Inm vivos: {immigrantStats.TrackedImmigrantsAlive,4} | " +
                $"Cand inm: {immigrantStats.TrackedImmigrantCandidates,4} | " +
                $"Padres inm: {immigrantStats.UniqueImmigrantParents,3} | " +
                $"Nac c/inm: {immigrantStats.BirthsWithImmigrantParent,3} | " +
                $"RR: {immigrantStats.ResidentResidentBirths,3} | " +
                $"RxI: {immigrantStats.ResidentImmigrantBirths,3} | " +
                $"IxI: {immigrantStats.ImmigrantImmigrantBirths,3}"
            );

            output.WriteLine(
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
                output.WriteLine(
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

                output.WriteLine(
                    $"         Origen padres inmigrantes -> {originSummary}"
                );
            }
        }
    }

    internal void Routes(IReadOnlyList<MigrationRouteStatistics> migrationRoutes)
    {
        output.WriteLine();

        output.WriteLine(
            "   Migraciones por ruta:"
        );

        if (
            migrationRoutes.Count == 0
        )
        {
            output.WriteLine(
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
                output.WriteLine(
                    $"      {route.OriginRegionName} -> " +
                    $"{route.DestinationRegionName}: " +
                    $"{route.Count,4} | " +
                    $"FitTerm media: {route.AverageThermalFitness:F3}"
                );
            }
        }
    }

    internal void IncomingHeader()
    {
        output.WriteLine(
            "   Inmigracion recibida:"
        );
    }

    internal void Incoming(string name, int incomingCount, double incomingThermalFitness)
    {
        output.WriteLine(
            $"      {name,-16} | " +
            $"Inmigrantes: {incomingCount,4} | " +
            $"FitTerm media: {incomingThermalFitness:F3}"
        );
    }

    internal static string FormatPatch(Patch patch, int count, double localTemperature, double biomass) =>
        $"{patch.Name}: " +
        $"Pop {count}, " +
        $"Temp {localTemperature:F1}C, " +
        $"Plant {patch.Plants.Biomass:F0}, " +
        $"ED {patch.Plants.EnergyDensity:F2}, " +
        $"Tough {patch.Plants.Toughness:F2}, " +
        $"Meat {biomass:F0}";

    internal void Patches(Region region, IEnumerable<string> patches)
    {
        string patchSummary = string.Join(" | ", patches);
        output.WriteLine(
            $"      Patches [{region.Name}] -> " +
            patchSummary
        );
    }
}
