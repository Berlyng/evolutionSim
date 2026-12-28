using System.Globalization;
using System.Text;
using EvolutionSim.Statistics;
using Observe;

[Trait("Category","Characterization")]
public class OutputTests
{
    [Fact]
    public void DetectorPrecedesPeriodicSummaryAndPatchDetail()
    {
        var observer = new Observer(Reference.Config(42) with { InitialPopulation = 100, Cycles = 50 });
        for (int t=1; t<=50; t++)
        {
            observer.Advance();
            var lines = observer.Text.Lines;
            if (t % 10 != 0 && t % 25 != 0) Assert.Empty(lines);
            if (t % 25 == 0) Assert.StartsWith($"[DETECTOR] Ciclo {t} |",lines[0]);
            if (t % 10 == 0)
            {
                int start = t == 50 ? 1 : 0;
                Assert.StartsWith($"Ciclo: {t} | Poblacion: {observer.Last!.Population} |",lines[start]);
                Assert.StartsWith("   Boom/Bust |",lines[start+1]);
            }
            Assert.Equal(t == 50 ? 3 : 0,lines.Count(x => x.Contains("Patches [")));
        }
    }

    [Fact]
    public void GenealogyUsesBomSemicolonEmptyParentsAndInvariantPrecision()
    {
        var path = Path.GetTempFileName();
        var old = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-ES");
            GenealogyCsvExporter.Export([new GenealogyRecord(Guid.Empty,null,null,0,0,1.25,2,1,24,3)],path);
            Assert.True(File.ReadAllBytes(path).AsSpan().StartsWith(Encoding.UTF8.Preamble));
            var lines = File.ReadAllLines(path);
            Assert.Equal("Id;ParentAId;ParentBId;Generation;BirthCycle;Speed;Size;Metabolism;OptimalTemperature;ThermalTolerance",lines[0]);
            Assert.Equal($"{Guid.Empty};;;0;0;1.250000;2.000000;1.000000;24.000000;3.000000",lines[1]);
            Assert.Equal(10,lines[1].Split(';').Length);
        }
        finally { CultureInfo.CurrentCulture = old; File.Delete(path); }
    }

    [Fact, Trait("KnownDefect","8")]
    public void StatisticsHeaderAdvertisesUnwrittenFounderFields()
    {
        var path = Path.GetTempFileName();
        try
        {
            var s = SimulationFactory.CreateDefault().State;
            var snapshot = SimulationStatisticsCollector.Capture(0,s.Population,0,0,s.World,1.25);
            CsvStatisticsExporter.Export([snapshot],path);
            var lines = File.ReadAllLines(path);
            Assert.Equal("Cycle;Population;Births;Deaths;PlantBiomass;SeedBank;RootBiomass;PlantsConsumed;" +
                "AverageSpeed;AverageSize;AverageMetabolism;SpeedStdDev;SizeStdDev;MetabolismStdDev;" +
                "MinSpeed;MaxSpeed;MinSize;MaxSize;MinMetabolism;MaxMetabolism;AverageEnergy;AverageMaxEnergy;" +
                "AverageFoodEfficiency;AveragePhysicalPerformance;AverageAbsorptionCapacity;AverageBasalMetabolicCost;" +
                "AverageActivityCost;AverageEnergyCost;AverageAge;AverageGeneration;MaxGeneration;FounderLineages;DominantFounderShare",lines[0]);
            var fields = lines[1].Split(';');
            Assert.Equal(33,lines[0].Split(';').Length);
            Assert.Equal(32,fields.Length);
            Assert.Equal("1.250000",fields[7]);
            Assert.Equal("50.000000",fields[20]);
            Assert.Empty(fields[^1]);
        }
        finally { File.Delete(path); }
    }
}
