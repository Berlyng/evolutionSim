using EvolutionSim.Evolution;
using EvolutionSim.Models;

public class CatalogIntegrityTests
{
    private static readonly string[] Inheritance =
    [
        "Speed", "Size", "Metabolism", "OptimalTemperature", "ThermalTolerance",
        "MeatAdaptation", "PredatoryDrive", "ExplorationDrive", "RiskTolerance",
        "ScavengingDrive", "MateSelectivity"
    ];

    private static readonly string[] Mutation =
    [
        "Speed", "Size", "Metabolism", "OptimalTemperature", "ThermalTolerance",
        "ExplorationDrive", "MeatAdaptation", "PredatoryDrive", "RiskTolerance",
        "ScavengingDrive", "MateSelectivity"
    ];

    [Fact]
    public void OrdersAndDefinitionsAreStableAndNeverExposeMutableStorage()
    {
        Assert.Same(GenomeTraitCatalog.InheritanceOrder, GenomeTraitCatalog.GeneticDistanceOrder);
        Assert.Same(GenomeTraitCatalog.MutationOrder, GenomeTraitCatalog.MutationOrder);
        Assert.Equal(Inheritance.Length, GenomeTraitCatalog.Definitions.Count);
        foreach (var order in new[] { GenomeTraitCatalog.InheritanceOrder,
            GenomeTraitCatalog.GeneticDistanceOrder, GenomeTraitCatalog.MutationOrder })
        {
            Assert.False(order is GenomeTraitId[] or IList<GenomeTraitId> or System.Collections.IList);
            Assert.False(order is System.Collections.ICollection);
            var copy = order.ToArray();
            copy[0] = copy[1];
            Assert.Equal("Speed", order[0].Value);
            foreach (var id in order) Assert.Equal(id, GenomeTraitCatalog.Get(id).Id);
        }
        Assert.False(GenomeTraitCatalog.Definitions is IList<GenomeTraitDefinition>);
        Assert.Same(GenomeTraitCatalog.Definitions, GenomeTraitCatalog.Definitions);
        Assert.Equal(Inheritance, GenomeTraitCatalog.InheritanceOrder.Select(t => t.Value));
        Assert.Equal(Mutation, GenomeTraitCatalog.MutationOrder.Select(t => t.Value));
    }

    [Fact]
    public void GeneticOperationsFollowTheHistoricalDrawsAndDistanceOrder()
    {
        var founders = SimulationFactory.Create(Reference.Config(42)).State.Population;
        var a = founders[0].Genome;
        var b = founders[1].Genome;
        var random = new Random(42);
        var expected = new Random(42);
        var recombiner = new GenomeRecombiner(random);
        var mutator = new GenomeMutator(random);
        var calculator = new GeneticDistanceCalculator();
        for (int i = 0; i < 32; i++)
        {
            var child = recombiner.Combine(a, b);
            double distance = 0;
            foreach (string name in Inheritance)
            {
                var id = new GenomeTraitId(name);
                var parent = expected.NextDouble() < 0.5 ? a : b;
                Assert.Equal(parent.GetTrait(id), child.GetTrait(id));
                double delta = (a.GetTrait(id) - child.GetTrait(id)) / GenomeTraitCatalog.Get(id).GeneticDistanceScale;
                distance += delta * delta;
            }
            Assert.Equal(Math.Sqrt(distance / Inheritance.Length), calculator.Calculate(a, child));
            var mutated = mutator.Mutate(child);
            foreach (string name in Mutation)
            {
                var id = new GenomeTraitId(name);
                var definition = GenomeTraitCatalog.Get(id);
                double value = child.GetTrait(id);
                if (expected.NextDouble() <= 0.05)
                    value = definition.ClampMutationValue(value + (expected.NextDouble() - 0.5) * definition.MutationStrength);
                Assert.Equal(value, mutated.GetTrait(id));
            }
        }
        Assert.Equal(expected.NextDouble(), random.NextDouble());
    }
}
