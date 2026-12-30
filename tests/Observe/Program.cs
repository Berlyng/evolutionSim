using System.Globalization;
using System.Text.Json;
using EvolutionSim.Simulation;
using Observe;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
static bool Fast(string mode) => mode switch
{
    "fast" => true,
    "normal" => false,
    _ => throw new ArgumentException("normal | fast")
};

if (args is ["allocations", var allocationMode])
    AllocationProbe.Run(Fast(allocationMode));
else if (args is ["worlds", var worlds, var alternating])
    Worlds.Run(int.Parse(worlds), bool.Parse(alternating));
else if (args is ["bench", var route16, var seed16, var n16, var c16, var warm16, var sample16,
    var seconds16, var mb16, var file16, var rev16])
    Benchmark.Run(route16, int.Parse(seed16), int.Parse(n16), int.Parse(c16), int.Parse(warm16),
        int.Parse(sample16), int.Parse(seconds16), int.Parse(mb16), file16, rev16);
else if (args is ["verify-modes", var normal, var fast, var trajectory, var end])
    ProjectionTrace.VerifyModes(normal, fast, trajectory, int.Parse(end));
else if (args is ["project-finish", var fullPath, var sourceSeed, var routeName, var maximum, var cutoff])
    ProjectionTrace.Record(fullPath, int.Parse(sourceSeed), Fast(routeName), int.Parse(maximum), int.Parse(cutoff), true);
else if (args is ["project", var file, var id, var modeName, var max, var until])
    ProjectionTrace.Record(file, int.Parse(id), Fast(modeName), int.Parse(max), int.Parse(until));
else if (args is ["compare-project", var original, var candidate, var report])
    Environment.ExitCode = ProjectionTrace.Compare(original, candidate, report) == 0 ? 0 : 1;
else if (args is ["profile", var kind, var count])
    Profile.Run(Fast(kind), int.Parse(count));
else if (args is ["diff", var left, var right])
    Console.WriteLine(JsonSerializer.Serialize(TraceFiles.Compare(left, right)));
else if (args is ["trace", var path, var source, var cycles, var route, var detail])
    TraceFiles.Record(path, SimulationConfig.Default with
    {
        RandomSeed = int.Parse(source),
        Cycles = int.Parse(cycles),
        FastExperimentMode = Fast(route)
    }, detail == "all" ? null : int.Parse(detail));
else if (args is [var root, var seed, var limit, var compare, var interval, var mode, var second])
    Campaign.Run(root, int.Parse(seed), int.Parse(second), int.Parse(limit), int.Parse(compare), int.Parse(interval), Fast(mode));
else throw new ArgumentException("output seed cycles compareUntil interval normal|fast secondSeed | profile mode cycles | trace path seed cycles mode all|cycle | diff expected observed");
