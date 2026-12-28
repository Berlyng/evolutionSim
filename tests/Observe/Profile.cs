using System.Diagnostics;
using System.Text.Json;
using EvolutionSim.Simulation;

namespace Observe;

public static class Profile
{
    public static void Run(bool fast, int cycles)
    {
        var config = SimulationConfig.Default with { RandomSeed = 42, FastExperimentMode = fast, Cycles = cycles };
        var warm = SimulationFactory.Create(config with { Cycles = 30 });
        while (warm.CanStep) warm.Step();
        GC.Collect();
        var process = Process.GetCurrentProcess();
        var bytes = GC.GetTotalAllocatedBytes(true);
        var gc = Enumerable.Range(0, 3).Select(GC.CollectionCount).ToArray();
        var timer = Stopwatch.StartNew();
        var engine = SimulationFactory.Create(config);
        while (engine.CanStep) engine.Step();
        timer.Stop();
        var allocated = GC.GetTotalAllocatedBytes(true) - bytes;
        process.Refresh();
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            config,
            engine.State.CurrentCycle,
            Population = engine.State.Population.Count,
            Seconds = timer.Elapsed.TotalSeconds,
            AllocatedBytes = allocated,
            HeapBytes = GC.GetTotalMemory(false),
            process.WorkingSet64,
            process.PeakWorkingSet64,
            Collections = gc.Select((start, i) => GC.CollectionCount(i) - start).ToArray()
        }));
    }
}
