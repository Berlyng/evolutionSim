using System.Diagnostics.Tracing;
using System.Text.Json;
using EvolutionSim.Simulation;

namespace Observe;

// GCAllocationTick es una muestra de volumen, no un censo exacto de objetos.
internal sealed class AllocationProbe : EventListener
{
    private readonly Dictionary<string,long> bytes = new();
    private volatile bool measuring;

    protected override void OnEventSourceCreated(EventSource source)
    {
        if (source.Name == "Microsoft-Windows-DotNETRuntime")
            EnableEvents(source, EventLevel.Verbose, (EventKeywords)1);
    }

    protected override void OnEventWritten(EventWrittenEventArgs e)
    {
        if (!measuring || e.EventId != 10 || e.PayloadNames == null || e.Payload == null) return;
        int type = e.PayloadNames.IndexOf("TypeName");
        int amount = e.PayloadNames.IndexOf("AllocationAmount64");
        if (type < 0 || amount < 0) return;
        string name = e.Payload[type]?.ToString() ?? "?";
        lock (bytes) bytes[name] = bytes.GetValueOrDefault(name) + Convert.ToInt64(e.Payload[amount]);
    }

    public static void Run(bool fast)
    {
        using var probe = new AllocationProbe();
        var engine = SimulationFactory.Create(SimulationConfig.Default with
            { RandomSeed = 42, Cycles = 150, FastExperimentMode = fast });
        probe.measuring = true;
        while (engine.CanStep) engine.Step();
        Thread.Sleep(250);
        probe.measuring = false;
        lock (probe.bytes)
        {
            if (probe.bytes.Count == 0) throw new InvalidDataException("GCAllocationTick");
            Console.WriteLine(JsonSerializer.Serialize(new { fast, population = engine.State.Population.Count,
                sampledBytes = probe.bytes.Values.Sum(),
                types = probe.bytes.OrderByDescending(x => x.Value).Take(25).ToDictionary() }));
        }
    }
}
