using System.Text.Json;
using System.Runtime.InteropServices;

if (args is ["update", var commit] && commit.Length == 40 && commit.All(Uri.IsHexDigit))
{
    foreach (int seed in new[] { 42, 123, 2026, 9999, 123456 })
    {
        var file = new { commit, Runtime = Environment.Version.ToString(), Platform = RuntimeInformation.OSDescription,
            Arch = RuntimeInformation.ProcessArchitecture.ToString(), Data = Reference.Run(seed) };
        File.WriteAllText($"tests/Baselines/{seed}.json", JsonSerializer.Serialize(file, new JsonSerializerOptions { WriteIndented = true }) + "\n");
        Console.WriteLine(seed);
    }
}
else if (args is ["bench"] or ["long"]) Benchmark.Run(args[0] == "long");
else throw new ArgumentException("update <sha> | bench | long");
