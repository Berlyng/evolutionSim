using Observe;

[Trait("Category", "Characterization")]
public class TelemetryTests
{
    [Fact]
    public void InterleavedEnginesKeepIndependentBirthStreaks()
    {
        var config = Reference.Config(42) with { Cycles = 2 };
        var first = new Observer(config);
        var second = new Observer(config);
        first.Advance();
        var snapshot = first.Last!;
        second.Advance();
        first.Advance();

        Assert.Equal(1, snapshot.BoomBustDiagnostics!.NoBirthStreak);
        Assert.Equal(2, first.Last!.BoomBustDiagnostics!.NoBirthStreak);
        Assert.Equal(1, second.Last!.BoomBustDiagnostics!.NoBirthStreak);
    }

    [Fact]
    public void RegionalSnapshotsKeepWorldOrderAndPatchMembership()
    {
        var observer = new Observer(Reference.Config(42) with { Cycles = 10 });
        observer.Advance();
        var first = observer.Last!;
        var counts = first.Regions.Select(r => r.Population).ToArray();
        for (int cycle = 2; cycle <= 10; cycle++) observer.Advance();

        Assert.Equal(counts, first.Regions.Select(r => r.Population));
        var result = observer.Last!;
        Assert.Equal(observer.State.World.Regions.Select(r => r.Id), result.Regions.Select(r => r.RegionId));
        Assert.Equal(result.Population, result.Regions.Sum(r => r.Population));
        foreach (var region in result.Regions)
        {
            Assert.All(region.Patches, p => Assert.Equal(region.RegionId, p.RegionId));
            Assert.Equal(region.Population, region.Patches.Sum(p => p.Population));
        }
    }
}
