using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using EvolutionSim.Evolution;
using EvolutionSim.Models;
using EvolutionSim.Simulation;

namespace Observe;

public static class Campaign
{
    private static readonly JsonSerializerOptions Pretty = new() { WriteIndented = true };
    private static string Hash(object value) =>
        Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value)));

    public static void Run(string root, int seed, int otherSeed, int limit, int compareUntil, int interval, bool fast)
    {
        if (interval < 1 || compareUntil < 1 || compareUntil > limit) throw new ArgumentOutOfRangeException();
        string FileName(string folder, string extension = "json")
        {
            Directory.CreateDirectory(Path.Combine(root, folder));
            return Path.Combine(root, folder, $"{seed}.{extension}");
        }
        var config = SimulationConfig.Default with { RandomSeed = seed, Cycles = limit };
        var right = config with { FastExperimentMode = fast, RandomSeed = otherSeed };
        var a = new Observer(config);
        var b = new Observer(right);
        using var samples = new StreamWriter(FileName("biodiversity", "csv")) { AutoFlush = true };
        using var trace = new StreamWriter(FileName("trajectories", "csv")) { AutoFlush = true };
        samples.WriteLine("cycle,population,valley,forest,plain,species,pending,lineages,meanDistance,maxDistance,phenotypeDistance,d01,d02,d12,migrations,births,deaths,size10,size50,size90,meat10,meat50,meat90,metabolism10,metabolism50,metabolism90");
        trace.WriteLine("cycle,chain");
        var gaps = new Dictionary<string, Difference>();
        var losses = new List<(int Cycle, int Region)>();
        var checks = new List<object>();
        int[] previous = [0, 0, 0];
        int compared = 0, peak = 0, candidateCensuses = 0, births = 0, deaths = 0, migrations = 0;
        string chain = "";
        bool stop = false;
        while (true)
        {
            int t = b.State.CurrentCycle;
            int[] counts = [0, 0, 0];
            foreach (var o in b.State.Population) counts[o.RegionId]++;
            for (int i = 0; i < counts.Length; i++)
                if (previous[i] > 0 && counts[i] == 0) losses.Add((t, i));
            previous = counts;
            peak = Math.Max(peak, b.State.DetectedSpecies.Count);
            if (b.Last is { } step)
            {
                births += step.Births; deaths += step.Deaths; migrations += step.Migrations;
                if (step.SpeciesDetectionRan && step.PendingSpeciesCandidates > 0) candidateCensuses++;
            }
            if (t <= compareUntil)
            {
                void Compare(string area, object? x, object? y, bool critical = true)
                {
                    if (!critical && gaps.ContainsKey(area)) return;
                    string expected = Hash(x!), observed = Hash(y!);
                    if (critical) chain = Hash(chain + expected);
                    if (expected == observed) return;
                    var d = Difference.Find(t, area, x, y);
                    if (d == null) return;
                    if (area == "Environment" && d.Metric.StartsWith("$.Regions[", StringComparison.Ordinal))
                        d = d with { Region = int.Parse(d.Metric.Split('[', ']')[1]) };
                    gaps.TryAdd(area, d);
                    stop |= critical;
                }
                string leftHash = a.PopulationHash(), rightHash = b.PopulationHash();
                chain = Hash(chain + leftHash);
                if (a.ComparePopulation(b, leftHash, rightHash) is { } diff)
                {
                    gaps.Add(diff.Area, diff);
                    stop = true;
                }
                Compare("Environment", a.EnvironmentState(), b.EnvironmentState());
                Compare("Common", a.Common(), b.Common());
                Compare("Census", a.Census(), b.Census());
                Compare("History", a.HistoryState(), b.HistoryState());
                Compare("CanStep", a.Engine.CanStep, b.Engine.CanStep);
                Compare("Statistics", a.Last?.GenomeStructure, b.Last?.GenomeStructure, false);
                Compare("Presentation", a.Last?.Regions.Count, b.Last?.Regions.Count, false);
                Compare("Text", a.Text.Lines, b.Text.Lines, false);
                if (t == limit) Compare("TerminalResult", a.Last, b.Last, false);
                if (!stop) compared++;
                if (t % interval == 0 || t == compareUntil || stop) trace.WriteLine($"{t},{chain}");
                if (t is 0 or 10 or 100 or 500 or 1000 or 1600 || t == compareUntil || stop)
                    checks.Add(new
                    {
                        Cycle = t,
                        Equal = !stop,
                        Population = b.State.Population.Count,
                        Regions = counts,
                        Species = b.State.DetectedSpecies.Count,
                        leftHash,
                        rightHash
                    });
            }
            if (t % interval == 0 || !b.Engine.CanStep || stop)
                Sample(samples, b, counts, births, deaths, migrations);
            if (t == compareUntil || t == 2000 || !b.Engine.CanStep || stop)
            {
                Save();
                if (!b.Engine.CanStep || stop) break;
            }
            if (t < compareUntil) a.Advance();
            b.Advance();
        }
        void Save()
        {
            var result = new { config, right, compareUntil, interval, compared, stop, checks, Differences = gaps.Values };
            File.WriteAllText(FileName("equivalence"), JsonSerializer.Serialize(result, Pretty));
            var summary = new
            {
                seed,
                b.State.CurrentCycle,
                Population = b.State.Population.Count,
                peak,
                candidateCensuses,
                births,
                deaths,
                migrations,
                GlobalExtinction = b.State.Population.Count == 0,
                LocalLosses = losses.Select(l => new { l.Cycle, l.Region }),
                Lineages = b.History.GetHistories().Select(h => new
                {
                    h.SpeciesId,
                    h.ParentSpeciesId,
                    h.FirstObservedCycle,
                    h.ConfirmedCycle,
                    h.EndCycle,
                    h.PeakPopulation,
                    h.LatestPopulation,
                    h.IsActive
                })
            };
            File.WriteAllText(FileName("summaries"), JsonSerializer.Serialize(summary, Pretty));
            Console.WriteLine($"{seed} C{b.State.CurrentCycle} compared={compared} stop={stop}");
        }
    }

    private static void Sample(TextWriter output, Observer observer, int[] counts, int births, int deaths, int migrations)
    {
        var s = observer.State;
        var pop = s.Population;
        var distance = new GeneticDistanceCalculator();
        var regional = new RegionalGeneticDivergenceCalculator(distance).Calculate(pop, s.World);
        string Pair(int i, int j) => regional.FirstOrDefault(x => x.RegionAId == i && x.RegionBId == j)?.Distance.ToString("F6") ?? "";
        var rng = new Random(17001 + s.CurrentCycle);
        double sum = 0, max = 0, phenotype = 0;
        int pairs = pop.Count < 2 ? 0 : 1024;
        for (int k = 0; k < pairs; k++)
        {
            int i = rng.Next(pop.Count), j = rng.Next(pop.Count - 1);
            var x = pop[i]; var y = pop[j >= i ? j + 1 : j];
            double d = distance.Calculate(x.Genome, y.Genome);
            sum += d; max = Math.Max(max, d);
            var p = x.Phenotype; var q = y.Phenotype;
            static double Sq(double z) => z * z;
            phenotype += Math.Sqrt((Sq(p.BodySize - q.BodySize) + Sq(p.Locomotion - q.Locomotion) +
                Sq(p.MetabolicEfficiency - q.MetabolicEfficiency) + Sq(p.FeedingSpecialization - q.FeedingSpecialization) +
                Sq(p.ThermalRegulation - q.ThermalRegulation)) / 5);
        }
        string Quantiles(Func<Organism, double> trait)
        {
            if (pop.Count == 0) return ",,";
            var values = pop.Select(trait).Order().ToArray();
            return string.Join(",", new[] { 1, 5, 9 }.Select(q => values[(values.Length - 1) * q / 10].ToString("F6")));
        }
        string values = pairs == 0 ? ",," : $"{sum / pairs:F6},{max:F6},{phenotype / pairs:F6}";
        output.WriteLine($"{s.CurrentCycle},{pop.Count},{string.Join(",", counts)},{s.DetectedSpecies.Count}," +
            $"{observer.Last?.PendingSpeciesCandidates ?? 0},{observer.History.GetHistories().Count},{values}," +
            $"{Pair(0, 1)},{Pair(0, 2)},{Pair(1, 2)},{migrations},{births},{deaths}," +
            $"{Quantiles(o => o.Size)},{Quantiles(o => o.MeatAdaptation)},{Quantiles(o => o.Metabolism)}");
    }
}
