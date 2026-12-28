using EvolutionSim.Ecology;

public class MigrationTests
{
    [Fact]
    public void CrossingsMatchIndividualsAndConnectedRegions()
    {
        var s = SimulationFactory.CreateDefault().State;
        var migration = new MigrationSystem(new Random(42), new CarcassSystem());
        var before = s.Population.ToDictionary(o => o.Id, o => (o.RegionId, o.Energy));
        int count = migration.Migrate(s.Population, s.World);
        Assert.True(count > 0);
        Assert.Equal(count, migration.LastMigrationEvents.Count);
        foreach (var crossing in migration.LastMigrationEvents)
        {
            var o = s.Population.Single(x => x.Id == crossing.OrganismId);
            var origin = before[o.Id];
            Assert.Equal(origin.RegionId, crossing.OriginRegionId);
            Assert.NotEqual(origin.RegionId, o.RegionId);
            Assert.Equal(crossing.DestinationRegionId, o.RegionId);
            Assert.Equal(o.RegionId, s.World.GetPatch(o.PatchId).RegionId);
            Assert.True(o.Energy < origin.Energy);
        }
    }
}
