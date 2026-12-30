using McdaToolkit.Core;
using McdaToolkit.Normalization;
using McdaToolkit.Normalization.Steps;
using McdaToolkit.Pipeline;

namespace McdaToolkit.Extensions.Algorithms.Vikor.IntegrationTests;

public class VikorTests
{
    [Fact]
    public void Test()
    {
        var expected = new[]
        {
            (Q: 0.37926719272743292, R: 0.14634146341463417, S: 0.52967479674796758),
            (Q: 0.98107653490328017, R: 0.29268292682926833, S: 0.65601626016260162),
            (Q: 0.88329979879275666, R: 0.30000000000000000, S: 0.59000000000000008),
            (Q: 0.09456740442655950, R: 0.10666666666666669, S: 0.42666666666666675),
            (Q: 0.24137931034482760, R: 0.20000000000000001, S: 0.37317073170731707),
        };
        var matrix = new[,]
        {
            { 3, 6, 4, 20, 2, 30000 },
            { 4, 4, 6, 15, 2.2, 32000 },
            { 6, 5, 9, 18, 3, 32100 },
            { 5, 6, 3, 23, 2.8, 28000 },
            { 4, 8, 7, 30, 1.5, 29000 },
        };
        var pipelineExecutor = new PipelineBuilder<double>()
            .ApplyCrispData(problem =>
            {
                problem.WithMatrix(matrix);
                problem.AddCriterion(c =>
                {
                    c.WithName("Weight 1");
                    c.WithType(CriterionType.Benefit);
                    c.WithWeight(0.1);
                });
                problem.AddCriterion(c =>
                {
                    c.WithName("Weight 2");
                    c.WithType(CriterionType.Benefit);
                    c.WithWeight(0.2);
                });
                problem.AddCriterion(c =>
                {
                    c.WithName("Weight 3");
                    c.WithType(CriterionType.Benefit);
                    c.WithWeight(0.1);
                });
                problem.AddCriterion(c =>
                {
                    c.WithName("Weight 4");
                    c.WithType(CriterionType.Cost);
                    c.WithWeight(0.2);
                });
                problem.AddCriterion(c =>
                {
                    c.WithName("Weight 5");
                    c.WithType(CriterionType.Cost);
                    c.WithWeight(0.1);
                });
                problem.AddCriterion(c =>
                {
                    c.WithName("Weight 6");
                    c.WithType(CriterionType.Cost);
                    c.WithWeight(0.3);
                });
            })
            .ApplyNormalizationStep(configure => configure.WithMethod(NormalizationMethod.Vector))
            .Build();

        var vikor = new VikorMethodBuilder<double>()
            .WithParameters(parameters => parameters.WithV(0.5))
            .Build();

        Assert.True(pipelineExecutor.IsSuccess(out var executor));
        var result = executor.Execute(vikor);
        Assert.True(result.IsSuccess(out var solved));

        Assert.Equal(0.25, solved.Solution.DQ);
        Assert.Null(solved.Solution.BestAlternativeIndex);
        Assert.Collection(
            solved.Solution.CompromiseSetIndices,
            i => Assert.Equal(4, i),
            i => Assert.Equal(5, i));
        Assert.Equal(5, solved.Solution.Alternatives.Count);
        
        Assert.Collection(
            solved.Solution.Alternatives,
            a =>
            {
                Assert.Equal(0.379267, a.Q, 6);
                Assert.Equal(0.146341, a.R, 6);
                Assert.Equal(0.529675, a.S, 6);
            },
            a =>
            {
                Assert.Equal(0.981077, a.Q, 6);
                Assert.Equal(0.292683, a.R, 6);
                Assert.Equal(0.656016, a.S, 6);
            },
            a =>
            {
                Assert.Equal(0.883300, a.Q, 6);
                Assert.Equal(0.300000, a.R, 6);
                Assert.Equal(0.590000, a.S, 6);
            },
            a =>
            {
                Assert.Equal(0.094567, a.Q, 6);
                Assert.Equal(0.106667, a.R, 6);
                Assert.Equal(0.426667, a.S, 6);
            },
            a =>
            {
                Assert.Equal(0.241379, a.Q, 6);
                Assert.Equal(0.200000, a.R, 6);
                Assert.Equal(0.373171, a.S, 6);
            });
    }
}
