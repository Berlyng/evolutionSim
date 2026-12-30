using System.Diagnostics;
using System.Reflection;
using System.Runtime;
using System.Text.Json;
using EvolutionSim.Evolution;
using EvolutionSim.Simulation;

namespace Observe;

internal static class Benchmark
{
    private static int[] Collections() => [GC.CollectionCount(0), GC.CollectionCount(1), GC.CollectionCount(2)];

    public static void Run(string mode, int seed, int initial, int limit, int warm, int sample,
        int seconds, int mb, string file, string revision)
    {
        if (initial < 1 || limit < 0 || warm < 0 || sample < 0 || seconds <= 0 || mb <= 0 ||
            mode is not ("normal" or "fast") || Debugger.IsAttached) throw new ArgumentException();
        var config = SimulationConfig.Default with { RandomSeed = seed, InitialPopulation = initial,
            Cycles = Math.Max(limit, 1), FastExperimentMode = mode == "fast" };
        if (warm > 0) Warm(config with { Cycles = warm });
        GC.Collect();
        using var process = Process.GetCurrentProcess();
        var gc = Collections();
        var pause = GC.GetTotalPauseDuration();
        long baseline = GC.GetTotalAllocatedBytes(true);
        var timer = Stopwatch.StartNew();
        var engine = SimulationFactory.Create(config);
        double init = timer.Elapsed.TotalSeconds;
        var state = engine.State;
        int max = initial, min = initial, births = 0, deaths = 0, migrations = 0;
        long processed = 0;
        double worst = 0, stepTime = 0, lastTime = 0;
        int previous = 0;
        string stop = "limit";
        var samples = new List<object>();
        while (state.CurrentCycle < limit && engine.CanStep)
        {
            processed += state.Population.Count;
            var start = Stopwatch.GetTimestamp();
            var result = engine.Step()!;
            double elapsed = Stopwatch.GetElapsedTime(start).TotalSeconds;
            stepTime += elapsed;
            worst = Math.Max(worst, elapsed);
            max = Math.Max(max, result.Population);
            min = Math.Min(min, result.Population);
            births += result.Births;
            deaths += result.Deaths;
            migrations += result.Migrations;
            int c = state.CurrentCycle;
            if (sample > 0 && (c % sample == 0 || !engine.CanStep))
            {
                process.Refresh();
                var pop = state.Population;
                var tracker = (SpeciesHistoryTracker)typeof(SimulationEngine)
                    .GetField("_speciesHistoryTracker", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine)!;
                var history = tracker.GetHistories();
                var info = GC.GetGCMemoryInfo();
                samples.Add(new {
                    c, n = pop.Count, species = state.DetectedSpecies.Count, lineages = history.Count,
                    ended = history.Count(h => !h.IsActive), observations = history.Sum(h => h.Observations.Count),
                    events = tracker.GetEvents().Count, births, deaths, migrations, result.PendingSpeciesCandidates,
                    regions = state.World.Regions.Select(r => pop.Count(o => o.RegionId == r.Id)).ToArray(),
                    plants = state.World.Regions.Sum(r => r.Patches.Sum(p => p.Plants.Biomass)),
                    result.CarcassBiomass, size = pop.Count == 0 ? 0 : pop.Average(o => o.Phenotype.BodySize),
                    diet = pop.Count == 0 ? 0 : pop.Average(o => o.Phenotype.FeedingSpecialization),
                    jaw = pop.Count == 0 ? 0 : pop.Average(o => o.Morphology.JawStrengthModifier),
                    loci = pop.Count == 0 ? 0 : pop.Average(o => o.Genome.StructuralLocusCount),
                    distance = history.Where(h => h.IsActive).Select(h => h.LatestAverageDistanceToCentroid).DefaultIfEmpty().Average(),
                    heap = GC.GetTotalMemory(false), rss = process.WorkingSet64,
                    allocated = GC.GetTotalAllocatedBytes() - baseline, gc = Collections().Zip(gc,(a,b)=>a-b).ToArray(),
                    loh = info.GenerationInfo.Length > 3 ? info.GenerationInfo[3].SizeAfterBytes : 0,
                    ms = (stepTime - lastTime) * 1000 / (c - previous)
                });
                previous = c;
                lastTime = stepTime;
            }
            if (timer.Elapsed.TotalSeconds > seconds) { stop = "time"; break; }
            if (GC.GetTotalMemory(false) > mb * 1000000L) { stop = "memory"; break; }
        }
        timer.Stop();
        var allocated = GC.GetTotalAllocatedBytes(true) - baseline;
        var pauses = (GC.GetTotalPauseDuration() - pause).TotalSeconds;
        process.Refresh();
        int cycles = state.CurrentCycle;
        if (state.Population.Count == 0) stop = "extinct";
        if (initial + births - deaths != state.Population.Count) throw new InvalidDataException("Balance");
        var row = new {
            revision, mode, seed, initial, limit, warm, sample, seconds, mb, cycles, stop, init, stepTime,
            total = timer.Elapsed.TotalSeconds, worst, min, max, final = state.Population.Count, processed,
            births, deaths, migrations, species = state.DetectedSpecies.Count, allocated, pauses,
            gc = Collections().Zip(gc,(a,b)=>a-b).ToArray(), heap = GC.GetTotalMemory(false),
            peak = process.PeakWorkingSet64, rss = process.WorkingSet64,
            server = GCSettings.IsServerGC, cpu = Environment.ProcessorCount,
            available = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes, samples
        };
        File.AppendAllText(file, JsonSerializer.Serialize(row) + Environment.NewLine);
    }

    private static void Warm(SimulationConfig config)
    {
        var engine = SimulationFactory.Create(config);
        while (engine.CanStep) engine.Step();
    }
}
