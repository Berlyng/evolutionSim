public class ClimateTests
{
    [Fact]
    public void ClimateAndPatchReferencesAreConsistent()
    {
        var e = SimulationFactory.CreateDefault();
        var world = e.State.World;
        var initial = world.Regions.Select(r => r.Temperature).ToArray();
        e.Step();
        Assert.Equal(1, world.Cycle);
        Assert.NotEqual(initial, world.Regions.Select(r => r.Temperature).ToArray());
        Assert.Equal(9, world.Patches.Count());
        foreach (var patch in world.Patches)
        {
            var region = world.GetRegion(patch.RegionId);
            Assert.Contains(patch, region.Patches);
            Assert.Equal(region.Temperature + patch.TemperatureOffset, patch.GetLocalTemperature(region.Temperature));
        }
    }
}
