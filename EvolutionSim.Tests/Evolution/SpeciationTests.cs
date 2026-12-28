using EvolutionSim.Models;
using EvolutionSim.Evolution;

[Trait("Category","Characterization")]
public class SpeciationTests
{
    private static SpeciesDetectionSystem Detector()
    {
        var d = new GeneticDistanceCalculator();
        return new SpeciesDetectionSystem(d,new MateCompatibilityCalculator(d),new EcologicalMateSimilarityCalculator());
    }

    private static List<Organism> Group(int count, double optimum, int region = 0) =>
        Enumerable.Range(0,count).Select(_ => new Organism(new Genome(1,1,1,optimum,3,.5,.5,.5,.5,.5,1),
            region,region*3)).ToList();

    [Theory]
    [InlineData(29,0)]
    [InlineData(30,1)]
    public void SmallGroupIsAbsorbedBelowThirty(int minority, int expected)
    {
        var detector = Detector();
        var p = Group(60,16);
        detector.Detect(p,0);
        p.AddRange(Group(minority,32));
        var displayed = Assert.Single(detector.Detect(p,25));
        Assert.Equal(expected,detector.PendingCandidateCount);
        Assert.Equal(p.Count,displayed.Population);
    }

    [Fact]
    public void GeographyAloneDoesNotSplitIdenticalGenomes()
    {
        var d = Detector();
        var p = Group(40,24,0).Concat(Group(40,24,2)).ToList();
        for (int t=0;t<=125;t+=25)
        {
            var s = Assert.Single(d.Detect(p,t));
            Assert.Equal(2,s.RegionPopulations.Count);
            Assert.Equal(0,d.PendingCandidateCount);
        }
    }

    [Fact]
    public void InterruptedCandidateRestartsAndFourthCensusConfirms()
    {
        var d = Detector();
        var root = Group(60,16);
        var split = root.Concat(Group(60,32)).ToList();
        var history = new SpeciesHistoryTracker();
        void Census(int t, List<Organism> p)
        {
            var list = d.Detect(p,t);
            history.RecordDetection(t,list);
            Assert.Equal(p.Count,list.Sum(g => g.Population));
        }
        Census(0,root);
        Census(25,split);
        Census(50,split);
        Assert.Equal(1,d.PendingCandidateCount);
        Census(75,root);
        Assert.Equal(0,d.PendingCandidateCount);
        for (int t=100;t<=150;t+=25)
        {
            Census(t,split);
            Assert.Single(history.GetHistories());
            Assert.Equal(1,d.PendingCandidateCount);
        }
        Census(175,split);
        var child = history.GetHistories().Single(h => h.ParentSpeciesId == 1);
        Assert.Equal(100,child.FirstObservedCycle);
        Assert.Equal(175,child.ConfirmedCycle);
        Assert.Equal(0,d.PendingCandidateCount);
        Census(200,root);
        var tree = new PhylogenyBuilder().Build(200,history.GetHistories());
        var node = tree.Nodes.Single(n => n.SpeciesId == child.SpeciesId);
        Assert.False(node.IsActive);
        Assert.Equal(200,node.EndCycle);
        Assert.Equal(1,node.Depth);
        Assert.Equal(child.SpeciesId,Assert.Single(tree.Edges).ChildSpeciesId);
        Assert.Contains(history.GetEvents(),e => e.Type == SpeciesHistoryEventType.NoLongerDetected);
    }

    [Fact]
    public void DistanceUsesScaledGeneticTraitsAndIgnoresStructuralLoci()
    {
        var a = Group(1,16)[0].Genome;
        var b = a.WithTrait(GenomeTraits.OptimalTemperature,24);
        var d = new GeneticDistanceCalculator();
        Assert.Equal(Math.Sqrt(1d/11),d.Calculate(a,b),12);
        Assert.Equal(d.Calculate(a,b),d.Calculate(b,a));
        var c = a.WithStructuralLoci([new GenomeLocus(1,1,1,true)]);
        Assert.NotEqual(new Organism(a,0,0).Phenotype,new Organism(c,0,0).Phenotype);
        Assert.Equal(0,d.Calculate(a,c));
        Assert.Equal(Math.Exp(-.7/11),new MateCompatibilityCalculator(d).CalculateCompatibility(a,b),12);
        Assert.Equal(Math.Exp(-1.2*.45*Math.Pow(8d/6,2)),new EcologicalMateSimilarityCalculator().Calculate(a,b),12);
    }

    [Fact, Trait("KnownDefect","9")]
    public void CompleteCentroidDiscontinuityCanTemporarilyHideAllLivingGroups()
    {
        var d = Detector();
        var p = Group(60,0);
        var replacement = Group(60,40);
        Assert.Equal(1,Assert.Single(d.Detect(p,0)).SpeciesId);
        Assert.True(new GeneticDistanceCalculator().Calculate(p[0].Genome,replacement[0].Genome) > .80);
        Assert.Empty(d.Detect(replacement,25));
        Assert.Equal(1,d.PendingCandidateCount);
        var resumed = Assert.Single(d.Detect(replacement,50));
        Assert.Equal(2,resumed.SpeciesId);
        Assert.Null(resumed.ParentSpeciesId);
    }
}
