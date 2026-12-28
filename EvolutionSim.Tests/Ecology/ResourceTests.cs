using EvolutionSim.World;

public class ResourceTests
{
    [Fact]
    public void CompetitorsShareFiniteBiomass()
    {
        var plants = new PlantPopulation(10, 0, 0, 20, 5, .2, 0, 0, 0, 5);
        plants.Grow();
        Assert.Equal(11, plants.Biomass);
        Assert.Equal(8, plants.Consume(8));
        Assert.Equal(3, plants.Consume(8));
        Assert.Equal(0, plants.Consume(1));
        Assert.Equal(0, plants.Biomass);
    }

    [Fact]
    public void RootsAndSeedsRegenerateAfterDepletion()
    {
        var plants = new PlantPopulation(0, 10, 10, 20, 10, 0, .1, .2, 0, 10);
        plants.Grow();
        Assert.Equal(3, plants.Biomass);
        Assert.Equal(8, plants.SeedBank);
    }
}
