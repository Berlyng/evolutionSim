using EvolutionSim.Ecology;
using Observe;

[Trait("Category", "Characterization")]
public class CarcassRegistrationTests
{
    [Fact]
    public void ConsumptionBetweenRegistrationsDoesNotReplenishAnExistingDeath()
    {
        var state = SimulationFactory.CreateDefault().State;
        var store = new CarcassSystem();
        var first = state.Population[0];
        var late = state.Population.Skip(1).First(x => x.PatchId == first.PatchId);
        var other = state.World.Regions.First(r => r.Id != first.RegionId);
        var remote = state.Population.Last();
        remote.MoveToLocation(other.Id, other.Patches.First().Id);
        double biomass = 0;
        double remoteBiomass = 0;
        void Check()
        {
            Assert.Equal(biomass, store.GetPatchBiomass(first.PatchId));
            Assert.Equal(biomass, store.GetRegionalBiomass(state.World, first.RegionId));
            Assert.Equal(remoteBiomass, store.GetPatchBiomass(remote.PatchId));
            Assert.Equal(remoteBiomass, store.GetRegionalBiomass(state.World, other.Id));
            Assert.Equal(biomass + remoteBiomass, store.GetTotalBiomass());
        }
        Check();
        first.Die();
        store.RegisterDeath(first);
        biomass = first.Size * 2.5;
        Check();
        double consumed = biomass / 2;
        Assert.Equal(consumed, store.ConsumeFromPatch(first.PatchId, consumed));
        biomass -= consumed;
        Check();
        store.RegisterDeath(first);
        Check();
        late.Die();
        store.RegisterDeath(late);
        biomass += late.Size * 2.5;
        Check();
        remote.Die();
        store.RegisterDeath(remote);
        remoteBiomass = remote.Size * 2.5;
        Check();
        store.AdvanceCycle(state.World);
        biomass *= .8;
        remoteBiomass *= .8;
        Check();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TwoScansDepositEachDeadOrganismOnceInPopulationOrder(bool fast)
    {
        var o = new Observer(Reference.Config(42) with { InitialPopulation = 45, Cycles = 3, FastExperimentMode = fast });
        var expected = new CarcassSystem();
        var old = o.State.Population;
        foreach (var item in old)
        {
            item.Die();
            expected.RegisterDeath(item);
        }
        o.Advance();
        var step = o.Last!;
        Assert.Equal(expected.GetTotalBiomass(), step.CarcassBiomass);
        Assert.Equal(old.Count, step.Deaths);
        Assert.Empty(o.State.Population);
        Assert.False(o.Engine.CanStep);
        foreach (var region in step.Regions)
        {
            Assert.Equal(expected.GetRegionalBiomass(o.State.World, region.RegionId), region.CarcassBiomass);
            foreach (var patch in region.Patches)
                Assert.Equal(expected.GetPatchBiomass(patch.PatchId), patch.CarcassBiomass);
        }
    }
}
