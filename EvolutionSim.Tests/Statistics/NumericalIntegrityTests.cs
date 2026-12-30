using System.Text.Json;
using EvolutionSim.Models;
using EvolutionSim.Statistics;

public class NumericalIntegrityTests
{
    [Fact]
    public void EmptySamplePreservesEventsAndResourcesAndSerializesStrictly()
    {
        var world = WorldFactory.CreateDefault();
        var empty = SimulationStatisticsCollector.Capture(19, [], 1, 4, world, 3.5);
        Assert.Equal(19, empty.Cycle);
        Assert.Equal(0, empty.Population);
        Assert.Equal(1, empty.Births);
        Assert.Equal(4, empty.Deaths);
        Assert.Equal(3.5, empty.PlantsConsumed);
        Assert.Equal(world.Patches.Sum(p => p.Plants.Biomass), empty.PlantBiomass);
        Assert.Equal(world.Patches.Sum(p => p.Plants.SeedBank), empty.SeedBank);
        Assert.Equal(world.Patches.Sum(p => p.Plants.RootBiomass), empty.RootBiomass);
        var json = JsonSerializer.SerializeToElement(empty);
        foreach (var field in json.EnumerateObject())
        {
            if (field.Name.StartsWith("Average") || field.Name.StartsWith("Min") ||
                field.Name.StartsWith("Max") || field.Name.EndsWith("StdDev"))
                Assert.Equal(0d, field.Value.GetDouble());
        }
        Assert.Equal(empty, json.Deserialize<SimulationSnapshot>());
    }

    [Fact]
    public void FoundersHaveMeasuredZeroAgeAndNonemptyStatisticsRetainTheirValues()
    {
        var s = SimulationFactory.Create(Reference.Config(42) with { InitialPopulation = 4 }).State;
        var one = SimulationStatisticsCollector.Capture(0, [s.Population[0]], 0, 0, s.World, 0);
        var many = SimulationStatisticsCollector.Capture(0, s.Population, 0, 0, s.World, 0);
        Assert.Equal(1, one.Population);
        Assert.Equal(0d, one.AverageAge);
        Assert.Equal(s.Population[0].Speed, one.AverageSpeed);
        Assert.Equal(0d, one.SpeedStdDev);
        Assert.Equal(4, many.Population);
        Assert.Equal(s.Population.Min(o => o.Size), many.MinSize);
        Assert.Equal(s.Population.Max(o => o.Metabolism), many.MaxMetabolism);
        Assert.Equal(s.Population.Average(o => o.Energy), many.AverageEnergy);
        Assert.Equal(many, JsonSerializer.SerializeToElement(many).Deserialize<SimulationSnapshot>());
    }

    [Fact]
    public void InvalidDataIsNotSilentlyReplaced()
    {
        var s = SimulationFactory.CreateDefault().State;
        var first = s.Population[0];
        var invalid = new Organism(first.Genome, first.RegionId, first.PatchId, double.NaN);
        var snapshot = SimulationStatisticsCollector.Capture(0, [invalid], 0, 0, s.World, double.PositiveInfinity);
        Assert.True(double.IsNaN(snapshot.AverageEnergy));
        Assert.True(double.IsPositiveInfinity(snapshot.PlantsConsumed));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LastLivingStepRegionalLossAndGlobalExtinctionRemainSerializable(bool fast)
    {
        var e = SimulationFactory.Create(Reference.Config(42) with
            { InitialPopulation = 10, Cycles = 4, FastExperimentMode = fast });
        var s = e.State;
        var away = s.World.Regions.First(r => r.Id != s.Population[0].RegionId);
        var migrant = s.Population[^1];
        migrant.MoveToLocation(away.Id, away.Patches.First().Id);
        migrant.Die();
        var before = e.Step()!;
        Assert.True(before.Population > 0);
        Assert.DoesNotContain(s.Population, o => o.RegionId == away.Id);
        if (!fast)
        {
            var region = before.Regions.Single(r => r.RegionId == away.Id);
            Assert.Equal(0, region.Population);
            Assert.Equal(0d, region.AverageSpeed);
            Assert.Equal(1, region.Deaths);
        }
        else Assert.Empty(before.Regions);
        JsonSerializer.Serialize(before);
        foreach (var organism in s.Population) organism.Die();
        var end = e.Step()!;
        Assert.True(end.IsExtinct);
        Assert.Equal(0, end.Population);
        Assert.Equal(before.Population, end.Deaths);
        Assert.Equal(0d, end.AverageGeneration);
        JsonSerializer.Serialize(end);
        var empty = SimulationStatisticsCollector.Capture(end.Cycle, s.Population, end.Births, end.Deaths, s.World, 0);
        Assert.Equal(end.Deaths, empty.Deaths);
        JsonSerializer.Serialize(empty);
        Assert.Null(e.Step());
        Assert.Equal(end.Cycle, s.CurrentCycle);
    }
}
