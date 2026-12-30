using System.Diagnostics;
using System.Text.Json;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Simulation;

var founders = SimulationFactory.Create(SimulationConfig.Default with { RandomSeed = 42 }).State.Population;
var a = founders[0].Genome;
var b = founders[1].Genome;
var recombiner = new GenomeRecombiner(new Random(42));
var mutator = new GenomeMutator(new Random(42));
var distance = new GeneticDistanceCalculator();

Measure("access", 2_000_000, () => GenomeTraitCatalog.InheritanceOrder.Count
    + GenomeTraitCatalog.MutationOrder.Count + GenomeTraitCatalog.GeneticDistanceOrder.Count);
Measure("enumeration", 500_000, () =>
{
    int sum = 0;
    foreach (var trait in GenomeTraitCatalog.MutationOrder) sum += trait.Value.Length;
    return sum;
});
Measure("distance", 100_000, () => distance.Calculate(a, b));
Measure("mutation", 50_000, () => mutator.Mutate(a).Speed);
Measure("recombination", 50_000, () => recombiner.Combine(a, b).Speed);

static void Measure(string operation, int count, Func<double> action)
{
    for (int i = 0; i < 10_000; i++) action();
    GC.Collect();
    double sum = 0;
    long start = GC.GetAllocatedBytesForCurrentThread();
    long time = Stopwatch.GetTimestamp();
    for (int i = 0; i < count; i++) sum += action();
    double ns = Stopwatch.GetElapsedTime(time).TotalNanoseconds / count;
    double bytes = (GC.GetAllocatedBytesForCurrentThread() - start) / (double)count;
    Console.WriteLine(JsonSerializer.Serialize(new { operation, count, ns, bytes, sum }));
}
