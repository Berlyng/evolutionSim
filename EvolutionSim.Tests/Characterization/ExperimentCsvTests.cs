using System.Reflection;
using System.Text.Json;
using EvolutionSim.Experiments;

[Trait("Category","Characterization")]
public class ExperimentCsvTests
{
    [Theory]
    [InlineData(typeof(BodySizeExperimentRunner),"body_size")]
    [InlineData(typeof(FeedingSpecializationExperimentRunner),"feeding_specialization")]
    [InlineData(typeof(LocomotionExperimentRunner),"locomotion")]
    [InlineData(typeof(MetabolicCouplingExperimentRunner),"metabolic_coupling")]
    [InlineData(typeof(ThermalRegulationExperimentRunner),"thermal_regulation")]
    public void ExportersPreserveCurrentSchemas(Type runner,string prefix)
    {
        // Los escritores son privados. Invocarlos sin RunDefault evita relanzar campañas completas.
        const string row = """[{"Seed":42,"Coupling":0.125,"FinalPopulation":5,"ValleOccupancy":{},"BosqueOccupancy":{},"LlanuraOccupancy":{}}]""";
        foreach (var (method,file) in new[] { ("WriteDetailCsv","study"), ("WriteSummaryCsv","summary") })
        {
            var export = runner.GetMethod(method,BindingFlags.NonPublic|BindingFlags.Static)!;
            var data = JsonSerializer.Deserialize(row, export.GetParameters()[1].ParameterType);
            var expected = File.ReadLines(Path.Combine(AppContext.BaseDirectory,"Schemas",
                $"{prefix}_parallel_{file}.csv")).First();
            var path = Path.GetTempFileName();
            try
            {
                export.Invoke(null,[path,data]);
                var actual = File.ReadAllLines(path);
                Assert.Equal(expected,actual[0]);
                Assert.True(actual.Length >= 2);
                foreach (var line in actual.Skip(1))
                    Assert.Equal(expected.Split(',').Length,line.Split(',').Length);
                if (file == "study") Assert.StartsWith("42,0.125",actual[1]);
            }
            finally { File.Delete(path); }
        }
    }
}
