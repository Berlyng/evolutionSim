using EvolutionSim.Ecology;
using Observe;

[Trait("Category","Characterization")]
public class BiologicalCycleTests
{
    [Fact]
    public void FoundersAgeAndNewbornsWaitForNextCycle()
    {
        var e = SimulationFactory.Create(Reference.Config(42));
        var r = e.Step()!;
        Assert.All(e.State.Population, o => Assert.Equal(1,o.Age));
        while (r.Births == 0 && r.Cycle < 20) r = e.Step()!;
        Assert.True(r.Births > 0, $"seed=42 C{r.Cycle}: missing first birth");
        var babies = e.State.Population.Where(o => o.Age == 0).ToArray();
        Assert.Equal(r.Births,babies.Length);
        var parents = e.State.Population.ToDictionary(o => o.Id);
        foreach (var baby in babies)
        {
            Assert.Equal(30,baby.Energy);
            Assert.Equal(1,baby.Generation);
            foreach (var id in new[] {baby.ParentAId,baby.ParentBId})
            {
                var parent = parents[id!.Value];
                Assert.Equal(parent.Age,parent.LastReproductionAge);
                Assert.Equal(parent.PatchId,baby.PatchId);
            }
        }
    }

    [Fact]
    public void DuplicateDeathIsIgnoredAndCarcassDecaysNextCycle()
    {
        var s = SimulationFactory.CreateDefault().State;
        var o = s.Population[0];
        o.Die();
        var store = new CarcassSystem();
        store.RegisterDeath(o);
        store.RegisterDeath(o);
        Assert.Equal(o.Size*2.5,store.GetPatchBiomass(o.PatchId));
        store.AdvanceCycle(s.World);
        Assert.Equal(o.Size*2.5*.8,store.GetTotalBiomass(),10);
    }
}
