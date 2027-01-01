using McdaToolkit.Core;
using McdaToolkit.Normalization;
using McdaToolkit.Normalization.Steps;
using McdaToolkit.Pipeline;

namespace McdaToolkit.Extensions.Algorithms.Topsis.IntegrationTests;

public class TopsisTests
{
    [Fact]
    public void Execute_WithVectorNormalization_ReturnsExpectedScores()
    {
        var matrix = new[,]
        {
            { 3, 6, 4, 20, 2, 30000 },
            { 4, 4, 6, 15, 2.2, 32000 },
            { 6, 5, 9, 18, 3, 32100 },
            { 5, 6, 3, 23, 2.8, 28000 },
            { 4, 8, 7, 30, 1.5, 29000 },
        };

        var built = new PipelineBuilder<double>()
            .ApplyCrispData(problem => problem
                .WithMatrix(matrix)
            .AddCriterion(c => c.WithName("Weight 1").WithType(CriterionType.Benefit).WithWeight(0.1))
            .AddCriterion(c => c.WithName("Weight 2").WithType(CriterionType.Benefit).WithWeight(0.2))
            .AddCriterion(c => c.WithName("Weight 3").WithType(CriterionType.Benefit).WithWeight(0.1))
            .AddCriterion(c => c.WithName("Weight 4").WithType(CriterionType.Cost).WithWeight(0.2))
            .AddCriterion(c => c.WithName("Weight 5").WithType(CriterionType.Cost).WithWeight(0.1))
            .AddCriterion(c => c.WithName("Weight 6").WithType(CriterionType.Cost).WithWeight(0.3)))
            .ApplyNormalizationStep(configure => configure.WithMethod(NormalizationMethod.Vector))
            .Build();

        var topsis = new TopsisMethodBuilder<double>().Build();

        Assert.True(built.IsSuccess(out var executor));
        var result = executor.Execute(topsis);
        Assert.True(result.IsSuccess(out var solved));

        Assert.Equal(4, solved.Solution.BestAlternativeIndex);
        Assert.Collection(
            solved.Solution.Alternatives,
            a => Assert.Equal(0.541054, a.Score, 1e-6),
            a => Assert.Equal(0.379463, a.Score, 1e-6),
            a => Assert.Equal(0.331271, a.Score, 1e-6),
            a => Assert.Equal(0.678936, a.Score, 1e-6),
            a => Assert.Equal(0.575241, a.Score, 1e-6));
    }
}
