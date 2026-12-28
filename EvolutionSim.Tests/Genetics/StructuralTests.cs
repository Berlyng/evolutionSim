using EvolutionSim.Evolution;
using EvolutionSim.Models;

public class StructuralTests
{
    [Fact]
    public void RecombinationCanExceedInnovationLimit()
    {
        int limit = GenomeStructuralMutationSettings.Default.MaximumStructuralLoci;
        var genome = SimulationFactory.CreateDefault().State.Population[0].Genome;
        Genome Parent(int offset) => genome.WithStructuralLoci(
            Enumerable.Range(offset, limit).Select(i => new GenomeLocus(i, i, .5, true)).ToArray());
        var a = Parent(1);
        var b = Parent(limit + 1);
        var structural = new Random(2042);
        var recombiner = new GenomeRecombiner(new Random(42), structural);
        var mutator = new GenomeMutator(new Random(43), structural);
        var counts = Enumerable.Range(0, 50)
            .Select(_ => mutator.Mutate(recombiner.Combine(a, b)).StructuralLocusCount);
        Assert.True(counts.Max() > limit);
    }
}
