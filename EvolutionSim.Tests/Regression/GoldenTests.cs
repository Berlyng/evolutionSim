using System.Text.Json;

public class GoldenTests
{
    private static JsonElement Expected(int seed)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Baselines", $"{seed}.json");
        return JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(path)).GetProperty("Data");
    }

    [Theory, Trait("Category", "Long")]
    [InlineData(42)]
    [InlineData(123)]
    [InlineData(2026)]
    [InlineData(9999)]
    [InlineData(123456)]
    public void FullTrajectory(int seed)
    {
        var expected = Expected(seed);
        var actual = JsonSerializer.SerializeToElement(Reference.Run(seed));
        foreach (var field in expected.EnumerateObject())
        {
            if (field.Name == "points") continue;
            Assert.Equal(JsonSerializer.Serialize(field.Value), JsonSerializer.Serialize(actual.GetProperty(field.Name)));
        }
        var points = expected.GetProperty("points");
        var observed = actual.GetProperty("points");
        Assert.Equal(points.GetArrayLength(), observed.GetArrayLength());
        for (int i = 0; i < points.GetArrayLength(); i++)
            Compare(points[i], observed[i]);
    }

    [Theory, Trait("Category", "Regression")]
    [InlineData(42)]
    [InlineData(123)]
    [InlineData(2026)]
    [InlineData(9999)]
    [InlineData(123456)]
    public void FirstTenCycles(int seed)
    {
        var points = Expected(seed).GetProperty("points");
        var observed = JsonSerializer.SerializeToElement(Reference.Run(seed, 10)).GetProperty("points");
        Compare(points[0], observed[0]);
        Compare(points[1], observed[1]);
    }

    private static void Compare(JsonElement expected, JsonElement observed)
    {
        foreach (var field in expected.EnumerateObject())
            Assert.True(JsonElement.DeepEquals(field.Value, observed.GetProperty(field.Name)),
                $"C{expected.GetProperty("CurrentCycle")} • {field.Name} difiere");
        Assert.True(JsonElement.DeepEquals(expected, observed));
    }
}
