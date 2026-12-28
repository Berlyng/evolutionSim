using System.Reflection;
using EvolutionSim.Evolution;
using EvolutionSim.Statistics;

[Trait("Category", "Characterization")]
public class ProjectionTests
{
    // Run the same contracts against the original private methods and each extraction.
    private static object Map(string name, object source)
    {
        var method = typeof(SimulationEngine).Assembly.GetTypes()
            .Where(t => t == typeof(SimulationEngine) || t.Namespace == "EvolutionSim.Statistics.Projections")
            .SelectMany(t => t.GetMethods(BindingFlags.Static | BindingFlags.NonPublic))
            .Single(m => m.Name == name);
        return method.Invoke(null, [source])!;
    }

    private static void SameFields(object source, object target, string? skip = null)
    {
        var fields = source.GetType().GetProperties();
        Assert.Equal(fields.Length, target.GetType().GetProperties().Length);
        foreach (var field in fields.Where(p => p.Name != skip))
        {
            var expected = field.GetValue(source);
            var actual = target.GetType().GetProperty(field.Name)!.GetValue(target);
            if (expected is double d)
                Assert.Equal(BitConverter.DoubleToInt64Bits(d), BitConverter.DoubleToInt64Bits((double)actual!));
            else if (expected is string)
                Assert.Same(expected, actual);
            else
                Assert.Equal(expected, actual);
        }
    }

    [Theory]
    [InlineData(typeof(MetabolicCohortDiagnostics), "MapCohort")]
    [InlineData(typeof(ThermalRegulationCohortDiagnostics), "MapThermalRegulationCohort")]
    [InlineData(typeof(BodySizeCohortDiagnostics), "MapBodySizeCohort")]
    [InlineData(typeof(LocomotionCohortDiagnostics), "MapLocomotionCohort")]
    [InlineData(typeof(FeedingSpecializationCohortDiagnostics), "MapFeedingSpecializationCohort")]
    public void CohortsCopyEveryFieldWithoutMutatingInputs(Type type, string method)
    {
        var ctor = type.GetConstructors().Single();
        foreach (bool empty in new[] { false, true })
        {
            object? Value(ParameterInfo p) => p.ParameterType == typeof(string)
                ? (empty ? null : new string('x', 4))
                : p.ParameterType == typeof(int) ? (object)(empty ? 0 : p.Position)
                : empty ? 0d : p.Position switch
                {
                    5 => double.NaN, 6 => double.PositiveInfinity, 7 => double.NegativeInfinity,
                    8 => -0d, 9 => double.MaxValue, _ => p.Position + .25
                };
            var values = ctor.GetParameters().Select(Value).ToArray();
            var input = ctor.Invoke(values);
            var result = Map(method, input);
            SameFields(ctor.Invoke(values), input);
            SameFields(input, result);
            Assert.Equal(result, Map(method, input));
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3)]
    public void PopulationProjectionMaterializesRegionsInInputOrder(int count)
    {
        var regions = Enumerable.Range(1, count).Reverse().Select(i =>
            new PopulationBoomBustRegionDiagnostics(i, $"R{i}", 0, 1, 2, .3, 4, double.PositiveInfinity,
                5, true, false, 6, true, 7, 8, 9)).ToList();
        var original = regions.ToArray();
        var input = new PopulationBoomBustDiagnostics(11, 0, 2, 3, 4, 5, 6, .7, 8, double.NaN, 9, 10, regions);
        var result = Assert.IsType<SimulationBoomBustDiagnosticsStepResult>(Map("MapBoomBustDiagnostics", input));
        SameFields(input, result, "Regions");
        Assert.Equal(original, regions);
        regions.Clear();
        Assert.Equal(count, result.Regions.Count);
        for (int i = 0; i < count; i++) SameFields(original[i], result.Regions[i]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EmptyPopulationRetainsRouteSpecificTelemetry(bool fast)
    {
        var engine = SimulationFactory.Create(SimulationConfig.Default with { Cycles = 2, FastExperimentMode = fast });
        foreach (var organism in engine.State.Population) organism.Die();
        var step = engine.Step()!;
        Assert.True(step.IsExtinct);
        Assert.Equal(fast, step.BoomBustDiagnostics is null);
        Assert.All(step.Regions, r => Assert.Equal(0, r.Population));
        Assert.Null(engine.Step());
    }
}
