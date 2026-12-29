using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using Observe;

[Trait("Category", "Characterization")]
public class PresentationTests
{
    // Hash of the original per-cycle line arrays, including silent cycles and empty lines.
    [Theory]
    [InlineData("", false, 25, "57A96FC343333AAD480416AD8132D7936CD1C6036578666A53C020382876A55E")]
    [InlineData("es-ES", false, 25, "8A5AD690AEE1A89BE6ED37285481660AB39E637017F1612CEF480BFE9C57EF03")]
    [InlineData("es-ES", true, 25, "54DA1FFA0276A7924E861D462FD14BDAC0911A32A285CE7939A68B83AEE87FA6")]
    [InlineData("", false, 7, "5F9E793AC27C1EA452F49CC92D7EA10E7C2C5D81AEF921E0FACDE7C02A6CA799")]
    public void MatchesDevelopThroughCycle100(string culture, bool fast, int interval, string expected)
        => Assert.Equal(expected, Transcript(culture, fast, interval));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ExtinctionPreservesFastSilence(bool fast)
    {
        var observer = new Observer(SimulationConfig.Default with { Cycles = 2, FastExperimentMode = fast });
        foreach (var organism in observer.State.Population) organism.Die();
        observer.Advance();
        Assert.True(observer.Last!.IsExtinct);
        if (fast) Assert.Empty(observer.Text.Lines);
        else Assert.Equal("EXTINCION TOTAL EN EL CICLO 1", Assert.Single(observer.Text.Lines));
    }

    private static string Transcript(string culture, bool fast, int interval)
    {
        var previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            var observer = new Observer(SimulationConfig.Default with
            {
                RandomSeed = 42, InitialPopulation = 100, Cycles = 100,
                FastExperimentMode = fast, SpeciesDetectionInterval = interval
            });
            var cycles = new List<string[]>();
            while (observer.Engine.CanStep)
            {
                observer.Advance();
                cycles.Add(observer.Text.Lines.ToArray());
            }
            return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(cycles)));
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }
}
