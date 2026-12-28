using System.Text.Json;
using System.Text.Json.Serialization;
using EvolutionSim.Simulation;
using EvolutionSim.Statistics;

namespace Observe;

public static class ProjectionTrace
{
    private static readonly JsonSerializerOptions Options = new()
    {
        NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals
    };

    public static void Record(string path, int seed, bool fast, int limit, int until, bool finish = false)
    {
        if (until < 1 || until > limit) throw new ArgumentOutOfRangeException(nameof(until));
        var observer = new Observer(SimulationConfig.Default with
        {
            RandomSeed = seed, FastExperimentMode = fast, Cycles = limit
        });
        var samples = new List<SimulationSnapshot>();
        using var output = File.CreateText(path);
        while (true)
        {
            int cycle = observer.State.CurrentCycle;
            var result = observer.Last;
            output.WriteLine(JsonSerializer.Serialize(new
            {
                seed, fast, limit, cycle,
                Population = observer.PopulationHash(),
                Environment = observer.EnvironmentState(),
                Common = observer.Common(),
                Census = observer.Census(),
                History = observer.HistoryState(),
                observer.Engine.CanStep,
                Result = result, Text = observer.Text.Lines
            }, Options));
            // The engine does not expose the collector's plantsConsumed argument.
            // Use the same explicit fixture on both revisions.
            if (result != null && result.Population > 0 && (cycle % 25 == 0 || cycle == until))
                samples.Add(SimulationStatisticsCollector.Capture(cycle, observer.State.Population,
                    result.Births, result.Deaths, observer.State.World, plantsConsumed: 0));
            if (cycle == until || !observer.Engine.CanStep) break;
            observer.Advance();
        }
        CsvStatisticsExporter.Export(samples, path + ".csv");
        if (finish)
        {
            while (observer.Engine.CanStep) observer.Advance();
            File.WriteAllText(path + ".end", JsonSerializer.Serialize(new
            {
                seed, observer.State.CurrentCycle, Population = observer.State.Population.Count,
                Species = observer.State.DetectedSpecies.Count
            }));
        }
    }

    // Independently recorded modes use the same chain as Campaign.Run.
    public static void VerifyModes(string normal, string fast, string trajectory, int until)
    {
        static string Hash(string value) => Convert.ToHexString(
            System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(value)));

        using var a = File.OpenText(normal);
        using var b = File.OpenText(fast);
        var checkpoints = File.ReadLines(trajectory).Skip(1).Select(line => line.Split(','))
            .ToDictionary(row => int.Parse(row[0]), row => row[1]);
        string chain = "";
        for (int cycle = 0; cycle <= until; cycle++)
        {
            using var left = JsonDocument.Parse(a.ReadLine() ?? throw new EndOfStreamException());
            using var right = JsonDocument.Parse(b.ReadLine() ?? throw new EndOfStreamException());
            var x = left.RootElement;
            var y = right.RootElement;
            if (x.GetProperty("fast").GetBoolean() || !y.GetProperty("fast").GetBoolean() ||
                x.GetProperty("cycle").GetInt32() != cycle)
                throw new InvalidDataException($"Invalid routes or index at {cycle}");
            foreach (string key in new[] { "seed", "limit", "cycle", "Population", "Environment", "Common", "Census", "History", "CanStep" })
            {
                var value = x.GetProperty(key);
                if (value.GetRawText() != y.GetProperty(key).GetRawText())
                    throw new InvalidDataException($"C{cycle} {key}");
                if (key is "seed" or "limit" or "cycle") continue;
                chain = Hash(JsonSerializer.Serialize(chain + (key == "Population" ? value.GetString() : Hash(value.GetRawText()))));
            }
            if (cycle % 25 == 0 || cycle == until)
            {
                if (checkpoints[cycle] != chain) throw new InvalidDataException($"C{cycle} historic chain");
                if (cycle == 1000 || cycle == 1600)
                    Console.WriteLine($"C{cycle} N={x.GetProperty("Result").GetProperty("Population")} Species={x.GetProperty("Census").GetProperty("Display").GetArrayLength()}");
            }
        }
        if (a.ReadLine() != null || b.ReadLine() != null) throw new InvalidDataException("Unexpected extra rows");
        Console.WriteLine($"States={until + 1}");
    }

    public static int Compare(string before, string after, string report)
    {
        using var left = File.OpenText(before);
        using var right = File.OpenText(after);
        using var log = File.CreateText(report);
        int rows = 0, differences = 0;
        while (true)
        {
            string? a = left.ReadLine(), b = right.ReadLine();
            if (a == null && b == null) break;
            if (a == null || b == null) throw new InvalidDataException($"Length mismatch at {rows}");
            if (a != b)
            {
                using var first = JsonDocument.Parse(a);
                using var second = JsonDocument.Parse(b);
                var root = first.RootElement;
                Visit(root, second.RootElement, "$");
                void Visit(JsonElement x, JsonElement y, string path)
                {
                    if (x.GetRawText() == y.GetRawText()) return;
                    if (x.ValueKind == JsonValueKind.Array && y.ValueKind == JsonValueKind.Array &&
                        x.GetArrayLength() == y.GetArrayLength())
                    {
                        int i = 0;
                        foreach (var pair in x.EnumerateArray().Zip(y.EnumerateArray()))
                            Visit(pair.First, pair.Second, $"{path}[{i++}]");
                        return;
                    }
                    if (x.ValueKind == JsonValueKind.Object && y.ValueKind == JsonValueKind.Object &&
                        x.EnumerateObject().Select(p => p.Name).SequenceEqual(y.EnumerateObject().Select(p => p.Name)))
                    {
                        foreach (var p in x.EnumerateObject()) Visit(p.Value, y.GetProperty(p.Name), path + "." + p.Name);
                        return;
                    }
                    differences++;
                    log.WriteLine(JsonSerializer.Serialize(new
                    {
                        seed = root.GetProperty("seed"), fast = root.GetProperty("fast"),
                        cycle = root.GetProperty("cycle"), path, before = x, after = y
                    }));
                }
            }
            rows++;
        }
        if (rows == 0) throw new InvalidDataException("Empty trace");
        if (!File.ReadAllBytes(before + ".csv").SequenceEqual(File.ReadAllBytes(after + ".csv")))
            throw new InvalidDataException("CSV mismatch");
        Console.WriteLine($"Rows={rows} Differences={differences} CSV=equal");
        return differences;
    }
}
