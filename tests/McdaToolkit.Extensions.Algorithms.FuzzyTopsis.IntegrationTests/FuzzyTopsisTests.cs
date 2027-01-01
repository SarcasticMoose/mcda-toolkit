using McdaToolkit.Core;
using McdaToolkit.Fuzzy.Linguistic;
using McdaToolkit.Fuzzy.Pipeline;
using McdaToolkit.Pipeline;
using McdaToolkit.Fuzzy.Validation.Errors;

namespace McdaToolkit.Extensions.Algorithms.FuzzyTopsis.IntegrationTests;

public class FuzzyTopsisTests
{
    private static readonly LinguisticScale<double> Ratings = LinguisticScales<double>.SevenLevelRating;
    private static readonly LinguisticScale<double> Weights = LinguisticScales<double>.SevenLevelWeight;

    // Expected values computed independently (Python, straight from the formulas in Chen, 2000).
    [Fact]
    public void Execute_WithLinguisticTerms_ReturnsExpectedScores()
    {
        var built = new PipelineBuilder<double>()
            .ApplyFuzzyData(problem => problem
                .WithMatrix(new[,]
                {
                    { "Good", "Very Good", "Fair", "Medium Good" },
                    { "Very Good", "Good", "Good", "Good" },
                    { "Medium Good", "Fair", "Very Good", "Fair" },
                }, Ratings)
                .AddCriterion(c => c.WithName("Experience").WithType(CriterionType.Benefit).WithWeight("High", Weights))
                .AddCriterion(c => c.WithName("Communication").WithType(CriterionType.Benefit).WithWeight("Very High", Weights))
                .AddCriterion(c => c.WithName("Personality").WithType(CriterionType.Benefit).WithWeight("Medium", Weights))
                .AddCriterion(c => c.WithName("Salary").WithType(CriterionType.Cost).WithWeight("Medium High", Weights)))
            .Build();

        Assert.True(built.IsSuccess(out var executor));
        var result = executor.Execute(new FuzzyTopsisMethodBuilder<double>().Build());
        Assert.True(result.IsSuccess(out var solved));

        Assert.Equal(2, solved.Solution.BestAlternativeIndex);
        Assert.Collection(
            solved.Solution.Alternatives,
            a => Assert.Equal(0.5677572615, a.Score, 1e-9),
            a => Assert.Equal(0.5833908204, a.Score, 1e-9),
            a => Assert.Equal(0.5242421684, a.Score, 1e-9));
    }

    [Fact]
    public void Build_Fails_ForUnknownTerm()
    {
        var built = new PipelineBuilder<double>()
            .ApplyFuzzyData(problem => problem
                .WithMatrix(new[,] { { "Good" }, { "Excellent" } }, Ratings)
                .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight("High", Weights)))
            .Build();

        Assert.True(built.IsFailure());
        Assert.IsType<UnknownLinguisticTermError>(Assert.Single(built.Errors));
    }
}
