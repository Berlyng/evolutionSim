using System.Diagnostics;
using System.Globalization;
using EvolutionSim.Output;
using EvolutionSim.Simulation;
using EvolutionSim.Statistics;

internal static class Benchmark
{
    public static void Run(bool extended)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        var report = Console.Out;
        using var sink = new StreamWriter(Stream.Null);
        Console.SetOut(sink);
        Measure(30, "normal", 0);
        Measure(30, "fast", 0);
        Measure(30, "console", 0);
        report.WriteLine("mode,rep,cycles,seconds,cps,organismsPerSecond,allocatedMB,heapEndMB,rssEndMB,gc0,gc1,gc2,maxPopulation,maxCapacity,maxSpecies,finalPopulation,captureUs");
        foreach (int n in extended ? new[] { 10000 } : new[] { 100, 1000 })
            for (int i = 1; i <= (extended ? 1 : 3); i++)
                foreach (var mode in extended ? new[] { "fast" } : n == 100 ? new[] { "normal", "console", "fast" } : new[] { "normal", "fast" })
                    Measure(n, mode, i);
        Console.SetOut(report);

        void Measure(int n, string mode, int rep)
        {
            GC.Collect();
            var before = GC.GetTotalAllocatedBytes(true);
            var g0 = GC.CollectionCount(0);
            var g1 = GC.CollectionCount(1);
            var g2 = GC.CollectionCount(2);
            long organisms = 0;
            int peak = 0, capacity = 0, species = 0;
            var timer = Stopwatch.StartNew();
            var engine = SimulationFactory.Create(Reference.Config(42) with { Cycles = n, FastExperimentMode = mode == "fast" },
                mode == "console" ? new ConsoleSimulationOutput() : NullSimulationOutput.Instance);
            var s = engine.State;
            while (true)
            {
                peak = Math.Max(peak, s.Population.Count);
                capacity = Math.Max(capacity, s.Population.Capacity);
                species = Math.Max(species, s.DetectedSpecies.Count);
                if (!engine.CanStep) break;
                organisms += s.Population.Count;
                engine.Step();
            }
            sink.Flush();
            timer.Stop();
            var t = timer.Elapsed.TotalSeconds;
            var allocated = GC.GetTotalAllocatedBytes(true) - before;
            var heap = GC.GetTotalMemory(false);
            g0 = GC.CollectionCount(0) - g0;
            g1 = GC.CollectionCount(1) - g1;
            g2 = GC.CollectionCount(2) - g2;
            var rss = Environment.WorkingSet;
            timer.Restart();
            for (int j = 0; j < 100; j++)
                SimulationStatisticsCollector.Capture(s.CurrentCycle, s.Population, 0, 0, s.World, 0);
            timer.Stop();
            if (rep > 0)
                report.WriteLine($"{mode},{rep},{s.CurrentCycle},{t:F4},{s.CurrentCycle/t:F2},{organisms/t:F0},{allocated/1e6:F2},{heap/1e6:F2},{rss/1e6:F2},{g0},{g1},{g2},{peak},{capacity},{species},{s.Population.Count},{timer.Elapsed.TotalMicroseconds/100:F2}");
        }
    }
}
