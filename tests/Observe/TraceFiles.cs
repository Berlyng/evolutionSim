using System.Security.Cryptography;
using System.Text.Json;
using EvolutionSim.Simulation;

namespace Observe;

// Para contrastar dos versiones, cada una escribe su propia traza en orden de ciclo.
public static class TraceFiles
{
    // Sin rebrote puede haber consumo/crecimiento infinito. Conservarlo literalmente.
    private static readonly JsonSerializerOptions TraceOptions = new()
    {
        NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    private static string Digest(object? value) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value, TraceOptions)));

    public static void Record(string path, SimulationConfig config, int? detailCycle)
    {
        if (detailCycle < 0 || detailCycle > config.Cycles) throw new ArgumentOutOfRangeException(nameof(detailCycle));
        var observer = new Observer(config);
        using var file = new StreamWriter(path);
        while (true)
        {
            int t = observer.State.CurrentCycle;
            if (detailCycle == t)
            {
                file.WriteLine(JsonSerializer.Serialize(new { Cycle = t }));
                foreach (var row in observer.Rows()) file.WriteLine(JsonSerializer.Serialize(row));
                file.WriteLine(JsonSerializer.Serialize(new
                {
                    Environment = observer.EnvironmentState(),
                    Common = observer.Common(),
                    Census = observer.Census(),
                    History = observer.HistoryState()
                }));
                file.WriteLine(JsonSerializer.Serialize(new { Result = observer.Last, Text = observer.Text.Lines }, TraceOptions));
                return;
            }
            if (detailCycle == null)
                file.WriteLine(JsonSerializer.Serialize(new
                {
                    Cycle = t,
                    Population = observer.PopulationHash(),
                    Environment = Digest(observer.EnvironmentState()),
                    Common = Digest(observer.Common()),
                    Census = Digest(observer.Census()),
                    History = Digest(observer.HistoryState()),
                    Result = Digest(observer.Last),
                    Text = Digest(observer.Text.Lines)
                }));
            if (!observer.Engine.CanStep)
            {
                if (detailCycle != null) throw new InvalidOperationException($"Stopped at C{t}");
                return;
            }
            observer.Advance();
        }
    }

    public static Difference? Compare(string left, string right)
    {
        using var a = File.OpenText(left);
        using var b = File.OpenText(right);
        int cycle = -1;
        while (true)
        {
            var x = a.ReadLine();
            var y = b.ReadLine();
            if (x == null && y == null)
            {
                if (cycle < 0) throw new InvalidDataException("Empty trace");
                return null;
            }
            if (x == null || y == null)
                return new(cycle + 1, "Trace", "EOF", x == null ? "end" : "row", y == null ? "end" : "row", null);
            var row = JsonSerializer.Deserialize<JsonElement>(x);
            if (row.TryGetProperty("Cycle", out var t)) cycle = t.GetInt32();
            if (x == y) continue;
            var other = JsonSerializer.Deserialize<JsonElement>(y);
            int? id = row.TryGetProperty("Id", out var i) ? i.GetInt32() : null;
            int? region = row.TryGetProperty("RegionId", out var r) ? r.GetInt32() : null;
            if (row.TryGetProperty("Id", out _) != other.TryGetProperty("Id", out _))
                return new(cycle, "Population", "Row", id.HasValue ? "individual" : "end",
                    id.HasValue ? "end" : "individual", null, region, id);
            var d = Difference.Find(cycle, id.HasValue ? "Population" : "Trace", row, other, region, id);
            if (d == null) continue;
            var parts = d.Metric.Split('.');
            string area = parts.Length > 1 ? parts[1].Split('[')[0] : d.Area;
            if (area is "Traits" or "StructuralLoci") area = "Genetics";
            if (d.Metric.StartsWith("$.Environment.Regions[", StringComparison.Ordinal))
                region = int.Parse(d.Metric.Split('[', ']')[1]);
            return d with { Area = area, Region = region };
        }
    }
}
