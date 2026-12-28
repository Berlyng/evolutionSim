using System.Collections;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Output;
using EvolutionSim.Simulation;

namespace Observe;

public record Difference(int Cycle, string Area, string Metric, string Expected, string Observed,
    double? Magnitude, int? Region = null, int? Organism = null)
{
    public static Difference? Find(int cycle, string area, object? left, object? right, int? region = null, int? id = null)
    {
        return Visit(JsonSerializer.SerializeToElement(left), JsonSerializer.SerializeToElement(right), "$");

        Difference? Visit(JsonElement a, JsonElement b, string path)
        {
            if (JsonElement.DeepEquals(a, b)) return null;
            if (a.ValueKind == b.ValueKind && a.ValueKind == JsonValueKind.Object)
            {
                foreach (var key in a.EnumerateObject().Concat(b.EnumerateObject()).Select(p => p.Name).Distinct())
                {
                    if (!a.TryGetProperty(key, out var x) || !b.TryGetProperty(key, out var y))
                        return new(cycle, area, path + "." + key, a.TryGetProperty(key, out _) ? "present" : "missing",
                            b.TryGetProperty(key, out _) ? "present" : "missing", null, region, id);
                    if (Visit(x, y, path + "." + key) is { } d) return d;
                }
            }
            if (a.ValueKind == b.ValueKind && a.ValueKind == JsonValueKind.Array)
            {
                if (a.GetArrayLength() != b.GetArrayLength())
                    return Visit(JsonSerializer.SerializeToElement(a.GetArrayLength()),
                        JsonSerializer.SerializeToElement(b.GetArrayLength()), path + ".Count");
                for (int i = 0; i < a.GetArrayLength(); i++)
                    if (Visit(a[i], b[i], $"{path}[{i}]") is { } d) return d;
            }
            double? delta = a.ValueKind == JsonValueKind.Number && b.ValueKind == JsonValueKind.Number
                ? Math.Abs(a.GetDouble() - b.GetDouble()) : null;
            return new(cycle, area, path, a.GetRawText(), b.GetRawText(), delta, region, id);
        }
    }
}

public sealed class TextProbe : ISimulationOutput
{
    public List<string> Lines { get; } = [];
    public void WriteLine() => Lines.Add("");
    public void WriteLine(string message) => Lines.Add(message);
}

public sealed class Observer
{
    private readonly Dictionary<Guid, int> ids = [];
    private readonly MemoryStream buffer = new();
    private readonly BinaryWriter writer;
    private readonly SimulationSystems systems;
    public readonly SpeciesHistoryTracker History;
    public readonly SimulationEngine Engine;
    public readonly TextProbe Text = new();
    public SimulationStepResult? Last { get; private set; }
    public SimulationState State => Engine.State;

    // Sólo lectura. Los resultados rápidos no publican estos datos.
    private static T Read<T>(object source, string field) =>
        (T)(source.GetType().GetField(field, BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(source)
            ?? throw new MissingFieldException(source.GetType().Name, field));

    public Observer(SimulationConfig config)
    {
        writer = new BinaryWriter(buffer);
        Engine = SimulationFactory.Create(config, Text);
        systems = Read<SimulationSystems>(Engine, "_systems");
        History = Read<SpeciesHistoryTracker>(Engine, "_speciesHistoryTracker");
        Register();
    }

    private void Register()
    {
        foreach (var o in State.Population) ids.TryAdd(o.Id, ids.Count);
    }

    public void Advance()
    {
        Text.Lines.Clear();
        Last = Engine.Step() ?? throw new InvalidOperationException("Terminal state");
        Register();
    }

    private int Key(Guid? id) => id is Guid value ? ids[value] : -1;

    public IEnumerable<object> Rows() => State.Population.Select(Row);

    private object Row(Organism o) => new
    {
        Id = Key(o.Id),
        ParentA = Key(o.ParentAId),
        ParentB = Key(o.ParentBId),
        o.Generation,
        o.RegionId,
        o.PatchId,
        o.Energy,
        o.Age,
        o.LastReproductionAge,
        Traits = o.Genome.Traits.OrderBy(t => t.Key.Value, StringComparer.Ordinal)
            .ToDictionary(t => t.Key.Value, t => t.Value),
        o.Genome.StructuralLoci,
        o.Phenotype,
        o.Morphology
    };

    // Orden binario fijo v1 para los once rasgos actuales. Se reutiliza un único búfer.
    public string PopulationHash()
    {
        buffer.Position = 0;
        var w = writer;
        foreach (var o in State.Population)
        {
            w.Write(Key(o.Id)); w.Write(Key(o.ParentAId)); w.Write(Key(o.ParentBId));
            w.Write(o.Generation); w.Write(o.RegionId); w.Write(o.PatchId); w.Write(o.Energy);
            w.Write(o.Age); w.Write(o.LastReproductionAge);
            if (o.Genome.Traits.Count != 11) throw new InvalidDataException("Update trait schema v1");
            w.Write(o.Speed); w.Write(o.Size); w.Write(o.Metabolism); w.Write(o.OptimalTemperature);
            w.Write(o.ThermalTolerance); w.Write(o.MeatAdaptation); w.Write(o.PredatoryDrive);
            w.Write(o.ExplorationDrive); w.Write(o.RiskTolerance); w.Write(o.ScavengingDrive); w.Write(o.MateSelectivity);
            w.Write(o.Genome.StructuralLocusCount);
            foreach (var l in o.Genome.StructuralLoci)
            {
                w.Write(l.LocusId); w.Write(l.FamilyId); w.Write(l.Value); w.Write(l.IsActive);
            }
            var p = o.Phenotype;
            w.Write(p.ThermalRegulation); w.Write(p.BodySize); w.Write(p.MetabolicEfficiency);
            w.Write(p.Locomotion); w.Write(p.FeedingSpecialization);
            var m = o.Morphology;
            w.Write(m.BodyScale); w.Write(m.LimbLengthModifier); w.Write(m.LimbRobustnessModifier);
            w.Write(m.InsulationModifier); w.Write(m.JawStrengthModifier); w.Write(m.DigestiveStructureModifier);
        }
        return Convert.ToHexString(SHA256.HashData(buffer.GetBuffer().AsSpan(0, (int)buffer.Position)));
    }

    public Difference? ComparePopulation(Observer other, string expected, string observed)
    {
        if (expected == observed) return null;
        var p = State.Population;
        var q = other.State.Population;
        for (int i = 0; i < Math.Min(p.Count, q.Count); i++)
        {
            var a = p[i];
            var d = Difference.Find(State.CurrentCycle, "Population", Row(a), other.Row(q[i]), a.RegionId, Key(a.Id));
            if (d != null) return d with
            {
                Area = d.Metric.StartsWith("$.Traits", StringComparison.Ordinal)
                || d.Metric.StartsWith("$.Structural", StringComparison.Ordinal) ? "Genetics" : d.Area
            };
        }
        return Difference.Find(State.CurrentCycle, "Population.Count", p.Count, q.Count)
            ?? new Difference(State.CurrentCycle, "Population", "BinaryHash", expected, observed, null);
    }

    public object EnvironmentState() => new
    {
        State.World.Cycle,
        Anomalies = Read<Dictionary<int, double>>(systems.ClimateSystem, "_weatherAnomalies").OrderBy(x => x.Key),
        Regions = State.World.Regions.OrderBy(r => r.Id).Select(r => new
        {
            r.Id,
            r.Temperature,
            Patches = r.Patches.OrderBy(p => p.Id).Select(p => new
            {
                p.Id,
                p.Plants.Biomass,
                p.Plants.RootBiomass,
                p.Plants.SeedBank,
                Carcass = systems.CarcassSystem.GetPatchBiomass(p.Id)
            })
        })
    };

    private static double[] Values(Genome g) => GenomeTraitCatalog.GeneticDistanceOrder.Select(g.GetTrait).ToArray();

    private IEnumerable<object> Groups(string field)
    {
        foreach (object item in Read<IEnumerable>(systems.SpeciesDetectionSystem, field))
        {
            object? Get(string name) => item.GetType().GetProperty(name)?.GetValue(item);
            yield return new
            {
                Id = Get("SpeciesId"),
                Parent = Get("ParentSpeciesId"),
                First = Get("FirstObservedCycle") ?? Get("FirstDetectedCycle"),
                Streak = Get("ConsecutiveDetections"),
                Center = Values((Genome)Get("Centroid")!)
            };
        }
    }

    public object Census() => new
    {
        NextId = Read<int>(systems.SpeciesDetectionSystem, "_nextSpeciesId"),
        Pending = Groups("_pendingCandidates"),
        Confirmed = Groups("_confirmedSpecies"),
        Display = State.DetectedSpecies.Select(s => new
        {
            s.SpeciesId,
            s.ParentSpeciesId,
            s.FirstDetectedCycle,
            s.Population,
            s.AverageDistanceToCentroid,
            Center = Values(s.Centroid),
            Regions = s.RegionPopulations.OrderBy(x => x.Key)
        })
    };

    public object Common() => Last is not { } r ? new { State.CurrentCycle } : new
    {
        r.Cycle,
        r.Population,
        r.Births,
        r.Deaths,
        r.HuntingKills,
        r.HuntingAttempts,
        r.ScavengingActions,
        r.GrazingActions,
        r.CarcassBiomass,
        r.HuntingEnergySpent,
        r.Migrations,
        r.LocalMovements,
        r.AverageGeneration,
        r.SpeciesDetectionRan,
        r.PendingSpeciesCandidates,
        r.IsExtinct
    };

    public object HistoryState() => new { Records = History.GetHistories(), Events = History.GetEvents() };
}
