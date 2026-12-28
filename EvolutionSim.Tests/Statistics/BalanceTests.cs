using EvolutionSim.Statistics;

public class BalanceTests
{
    [Fact]
    public void PopulationAndSpatialTotalsAgree()
    {
        var e = SimulationFactory.Create(Reference.Config(123) with { Cycles = 15, InitialPopulation = 200 });
        var s = e.State;
        int previous = s.Population.Count, births = 0, migrations = 0, deaths = 0;
        var known = s.Population.Select(o => o.Id).ToHashSet();
        while (e.Step() is { } r)
        {
            Assert.Equal(previous + r.Births - r.Deaths, r.Population);
            Assert.Equal(s.Population.Count, r.Population);
            Assert.Equal(r.Population, r.Regions.Sum(a => a.Population));
            Assert.Equal(r.Population, r.Regions.SelectMany(a => a.Patches).Sum(a => a.Population));
            Assert.Equal(r.Migrations, r.MigrationRoutes.Sum(a => a.Count));
            Assert.Equal(r.Population, s.Population.Select(o => o.Id).Distinct().Count());
            foreach (var o in s.Population)
            {
                Assert.True(o.IsAlive && double.IsFinite(o.Energy));
                Assert.Equal(o.RegionId, s.World.GetPatch(o.PatchId).RegionId);
                if (o.Generation > 0)
                {
                    Assert.Contains(o.ParentAId!.Value, known);
                    Assert.Contains(o.ParentBId!.Value, known);
                }
            }
            known.UnionWith(s.Population.Select(o => o.Id));
            foreach (var patch in s.World.Patches)
            {
                var p = patch.Plants;
                Assert.InRange(p.Biomass, 0, p.CarryingCapacity);
                Assert.InRange(p.RootBiomass, 0, p.RootCapacity);
                Assert.InRange(p.SeedBank, 0, p.SeedBankCapacity);
            }
            var snapshot = SimulationStatisticsCollector.Capture(r.Cycle, s.Population, r.Births, r.Deaths, s.World, 0);
            Assert.Equal(s.Population.Average(o => o.Speed), snapshot.AverageSpeed, 10);
            previous = r.Population;
            births += r.Births;
            deaths += r.Deaths;
            migrations += r.Migrations;
        }
        Assert.True(births > 0 && deaths > 0 && migrations > 0);
    }
}
