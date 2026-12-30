using System.Diagnostics;
using System.Text.Json;
using EvolutionSim.Simulation;

namespace Observe;

internal static class Worlds
{
    private static SimulationConfig Config(int i) => SimulationConfig.Default with
    {
        RandomSeed = 42 + i, InitialPopulation = 200, Cycles = 30, FastExperimentMode = i % 2 == 1
    };

    public static void Run(int count, bool alternate)
    {
        if (count is < 1 or > 16) throw new ArgumentOutOfRangeException(nameof(count));
        var ids = Enumerable.Range(0, count).ToArray();
        var warm = SimulationFactory.Create(Config(0));
        while (warm.CanStep) warm.Step();
        var before = GC.GetTotalMemory(true);
        var engines = new SimulationEngine?[count];
        var watch = Stopwatch.StartNew();
        double init = 0;
        long peak = 0;
        foreach (int i in ids)
        {
            long t = Stopwatch.GetTimestamp();
            engines[i] = SimulationFactory.Create(Config(i));
            init += Stopwatch.GetElapsedTime(t).TotalSeconds;
            if (!alternate)
            {
                while (engines[i]!.CanStep) engines[i]!.Step();
                watch.Stop();
                peak = Math.Max(peak, GC.GetTotalMemory(true) - before);
                engines[i] = null;
                watch.Start();
            }
        }
        if (alternate)
        {
            for (int cycle = 0; cycle < 30; cycle++)
                foreach (var engine in engines) engine!.Step();
            watch.Stop();
            peak = GC.GetTotalMemory(true) - before;
            GC.KeepAlive(engines);
        }
        watch.Stop();

        // Contraste separado del cronómetro. Reiniciar el primer mundo a mitad
        // de la campaña obliga a que termine después de sus vecinos.
        var reference = ids.Select(i =>
        {
            var o = new Observer(Config(i));
            var rows = new List<string>();
            while (o.Engine.CanStep) rows.Add(Advance(o));
            return rows;
        }).ToArray();
        var worlds = ids.Select(i => new Observer(Config(i))).ToArray();
        int checks = 0;
        for (int step = 0; step < 45; step++)
        {
            if (step == 15) worlds[0] = new Observer(Config(0));
            foreach (int i in ids)
            {
                var w = worlds[i];
                if (!w.Engine.CanStep)
                {
                    if (w.Engine.Step() != null) throw new InvalidOperationException();
                    continue;
                }
                if (reference[i][w.State.CurrentCycle] != Advance(w)) throw new InvalidDataException();
                checks++;
            }
        }
        Console.WriteLine(JsonSerializer.Serialize(new { count, alternate, init,
            total = watch.Elapsed.TotalSeconds, retained = peak, checks }));
    }

    private static string Advance(Observer o)
    {
        o.Advance();
        return JsonSerializer.Serialize(new { hash = o.PopulationHash(), env = o.EnvironmentState(),
            common = o.Common(), census = o.Census(), history = o.HistoryState() });
    }
}
