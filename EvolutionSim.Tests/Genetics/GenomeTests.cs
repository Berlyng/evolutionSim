using EvolutionSim.Evolution;
using EvolutionSim.Models;

public class GenomeTests
{
    [Fact]
    public void ChildInheritsEachTraitFromOneParent()
    {
        var parents = SimulationFactory.CreateDefault().State.Population;
        var a = parents[0].Genome;
        var b = parents[1].Genome;
        var original = a.Traits.ToArray();
        var child = new GenomeRecombiner(new Random(42)).Combine(a, b);
        Assert.NotSame(a, child);
        Assert.Equal(a.Traits.Count, child.Traits.Count);
        foreach (var (key, value) in child.Traits)
            Assert.Contains(value, new[] { a.GetTrait(key), b.GetTrait(key) });
        var edited = child.WithTrait(GenomeTraits.Speed, -1);
        Assert.Equal(GenomeTraitCatalog.Get(GenomeTraits.Speed).GenomeMinimum, edited.Speed);
        Assert.NotEqual(edited.Speed, child.Speed);
        Assert.Equal(original, a.Traits.ToArray());
    }

    [Fact]
    public void SeededMutationsRespectCatalogAndStructuralLimits()
    {
        var original = SimulationFactory.CreateDefault().State.Population[0].Genome;
        var parent = original.Traits.ToArray();
        var mutator = new GenomeMutator(new Random(42), new Random(2042));
        var genome = original;
        bool structural = false;
        for (int i = 0; i < 300; i++)
        {
            genome = mutator.Mutate(genome);
            structural |= genome.StructuralLocusCount > 0;
            Assert.InRange(genome.StructuralLocusCount, 0, 24);
            Assert.Equal(genome.StructuralLocusCount, genome.StructuralLoci.Select(l => l.LocusId).Distinct().Count());
            foreach (var (key, value) in genome.Traits)
            {
                var definition = GenomeTraitCatalog.Get(key);
                Assert.True(double.IsFinite(value));
                Assert.InRange(value, definition.MutationMinimum, definition.MutationMaximum);
            }
        }
        Assert.True(structural);
        Assert.NotEqual(original.Speed, genome.Speed);
        Assert.Equal(parent, original.Traits.ToArray());
        Assert.Empty(original.StructuralLoci);
    }
}

