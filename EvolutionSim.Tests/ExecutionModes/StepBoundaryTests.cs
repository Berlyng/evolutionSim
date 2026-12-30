using Observe;

public class StepBoundaryTests
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(7, 3)]
    [InlineData(12, 4)]
    public void StageOrderPreservesCensusAndTerminalOutput(int limit, int interval)
    {
        var config = Reference.Config(42) with
        {
            InitialPopulation = 120,
            Cycles = limit,
            SpeciesDetectionInterval = interval
        };
        var normal = new Observer(config with { FastExperimentMode = false });
        var fast = new Observer(config with { FastExperimentMode = true });

        for (int cycle = 1; cycle <= limit; cycle++)
        {
            int initial = normal.State.Population.Count;
            normal.Advance();
            fast.Advance();
            var full = normal.Last!;
            var other = fast.Last!;

            Assert.Equal(cycle, full.Cycle);
            Assert.Equal(cycle, other.Cycle);
            Assert.Equal(initial + full.Births - full.Deaths, full.Population);
            Assert.Equal(full.Births, other.Births);
            Assert.Equal(full.Deaths, other.Deaths);
            Assert.Equal(cycle % interval == 0, full.SpeciesDetectionRan);
            Assert.Equal(full.SpeciesDetectionRan, other.SpeciesDetectionRan);
            Assert.Equal(normal.PopulationHash(), fast.PopulationHash());
            Assert.Equal(full.CarcassBiomass, other.CarcassBiomass);
            Assert.Equal(cycle == limit, other.Regions.Count > 0);
        }

        Assert.Null(normal.Engine.Step());
        Assert.Null(fast.Engine.Step());
    }
}
