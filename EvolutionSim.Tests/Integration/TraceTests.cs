using Observe;

public class TraceTests
{
    [Fact, Trait("Category","Integration")]
    public void TwoPassDiffFindsCycleThenIndividualWithoutRawGuid()
    {
        var dir = Directory.CreateTempSubdirectory();
        var a = Path.Combine(dir.FullName,"a");
        var b = Path.Combine(dir.FullName,"b");
        var config = Reference.Config(42) with { InitialPopulation = 60, Cycles = 3 };
        try
        {
            TraceFiles.Record(a,config,null);
            TraceFiles.Record(b,config,null);
            Assert.Null(TraceFiles.Compare(a,b));
            var other = config with { RandomSeed = 123 };
            TraceFiles.Record(b,other,null);
            var d = TraceFiles.Compare(a,b)!;
            Assert.Equal(0,d.Cycle);
            Assert.Equal("Population",d.Area);
            TraceFiles.Record(a,config,d.Cycle);
            TraceFiles.Record(b,other,d.Cycle);
            var detail = TraceFiles.Compare(a,b)!;
            Assert.Equal(0,detail.Organism);
            Assert.NotNull(detail.Magnitude);
        }
        finally { dir.Delete(true); }
    }

    [Fact, Trait("Category","Experiment")]
    public void SamplingIntervalDoesNotChangeTrajectory()
    {
        var dir = Directory.CreateTempSubdirectory();
        try
        {
            string Run(int interval)
            {
                var root = Path.Combine(dir.FullName,interval.ToString());
                Campaign.Run(root,42,42,30,30,interval,true);
                var last = File.ReadLines(Path.Combine(root,"trajectories","42.csv")).Last();
                var result = File.ReadAllText(Path.Combine(root,"equivalence","42.json"));
                Assert.Contains("\"stop\": false",result);
                return last;
            }
            Assert.Equal(Run(1),Run(10));
        }
        finally { dir.Delete(true); }
    }
}
