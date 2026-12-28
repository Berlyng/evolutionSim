using System.Security.Cryptography;
using System.Text.Json;
using EvolutionSim.Simulation;

public sealed class Reference
{
    public static SimulationConfig Config(int seed) => new(seed, 1000, 1000, 50, 20, 90, 25, 30, 25, .125, false)
    {
        ThermalRegulationEcologicalCoupling = .125,
        BodySizeEcologicalCoupling = 0,
        LocomotionEcologicalCoupling = 0,
        FeedingSpecializationEcologicalCoupling = 0
    };

    private readonly Dictionary<Guid, int> ids = new();
    public void Observe(SimulationState state)
    {
        foreach (var o in state.Population)
            ids.TryAdd(o.Id, ids.Count);
    }

    private int? Parent(Guid? id) => id.HasValue ? ids[id.Value] : null;

    public string Digest(SimulationState state)
    {
        var rows = state.Population.Select(o => new
        {
            Id = ids[o.Id], A = Parent(o.ParentAId), B = Parent(o.ParentBId),
            o.Generation, o.Age, o.LastReproductionAge, o.Energy, o.RegionId, o.PatchId,
            Traits = o.Genome.Traits.OrderBy(t => t.Key.ToString(), StringComparer.Ordinal), o.Genome.StructuralLoci,
            o.Phenotype, o.Morphology
        });
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(rows)));
    }

    public static object Run(int seed, int limit = 1000)
    {
        var config = Config(seed) with { Cycles = limit };
        var engine = SimulationFactory.Create(config);
        var s = engine.State;
        var tracker = new Reference();
        var points = new List<object>();
        SimulationStepResult? step = null;
        int births = 0, deaths = 0;
        while (true)
        {
            tracker.Observe(s);
            var p = s.Population;
            if (s.CurrentCycle is 0 or 10 or 100 or 500 or 1000 || !engine.CanStep)
            {
                double Mean(Func<EvolutionSim.Models.Organism, double> f) =>
                    p.Count == 0 ? 0 : p.Average(f);
                points.Add(new
                {
                    s.CurrentCycle, Population = p.Count, births, deaths,
                    Energy = Mean(o => o.Energy),
                    SpeedSD = Math.Sqrt(Math.Max(0, Mean(o => o.Speed * o.Speed) - Math.Pow(Mean(o => o.Speed), 2))),
                    Thermal = Mean(o => o.Phenotype.ThermalRegulation),
                    Metabolic = Mean(o => o.Phenotype.MetabolicEfficiency),
                    Species = s.DetectedSpecies.OrderBy(x => x.SpeciesId).Select(x => new
                    {
                        x.SpeciesId, x.ParentSpeciesId, x.FirstDetectedCycle, x.Population, x.AverageDistanceToCentroid
                    }).ToArray(),
                    Regions = s.World.Regions.OrderBy(r => r.Id).Select(r => new
                    {
                        r.Id, r.Name, r.Temperature, Population = p.Count(o => o.RegionId == r.Id),
                        Plants = r.Patches.OrderBy(a => a.Id).Select(a => new
                        {
                            a.Id, a.Plants.Biomass, a.Plants.RootBiomass, a.Plants.SeedBank
                        }).ToArray()
                    }).ToArray(),
                    Carcass = step?.CarcassBiomass ?? 0, step?.SpeciesHistoryEvents, step?.Phylogeny,
                    BiologicalHash = tracker.Digest(s)
                });
            }
            if (!engine.CanStep) break;
            step = engine.Step()!;
            births += step.Births;
            deaths += step.Deaths;
        }
        return new { Format = 1, seed, config, points, End = s.Population.Count == 0 ? "extinction" : "limit", s.CurrentCycle };
    }
}

