using McdaToolkit.Core;
using McdaToolkit.Extensions.Algorithms.Topsis;
using McdaToolkit.Fuzzy.Defuzzification;
using McdaToolkit.Fuzzy.Linguistic;
using McdaToolkit.Fuzzy.Pipeline;
using McdaToolkit.Normalization;
using McdaToolkit.Normalization.Steps;
using McdaToolkit.Pipeline;

namespace McdaToolkit.Extensions.Algorithms.FuzzyTopsis.IntegrationTests;

public class DefuzzifyComparisonTests
{
    private static readonly LinguisticScale<double> Ratings = LinguisticScales<double>.SevenLevelRating;
    private static readonly LinguisticScale<double> Weights = LinguisticScales<double>.SevenLevelWeight;

    // One description of the problem ranked by the fuzzy method and, after defuzzification, by the crisp one.
    [Fact]
    public void SameData_RankedByFuzzyAndCrispMethod()
    {
        var built = new PipelineBuilder<double>()
            .ApplyFuzzyData(problem => problem
                .WithMatrix(new[,]
                {
                    { "Good", "Very Good", "Fair" },
                    { "Very Good", "Good", "Good" },
                    { "Medium Good", "Fair", "Very Good" },
                }, Ratings)
                .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight("High", Weights))
                .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight("Very High", Weights))
                .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight("Medium", Weights)))
            .Build();
        Assert.True(built.IsSuccess(out var fuzzy));

        var crispBuilt = fuzzy
            .Defuzzify(DefuzzificationMethod.Centroid)
            .ApplyNormalizationStep(n => n.WithMethod(NormalizationMethod.Vector))
            .Build();
        Assert.True(crispBuilt.IsSuccess(out var crisp));

        Assert.True(fuzzy.Execute(new FuzzyTopsisMethodBuilder<double>().Build()).IsSuccess(out var byFuzzy));
        Assert.True(crisp.Execute(new TopsisMethodBuilder<double>().Build()).IsSuccess(out var byCrisp));
        Assert.Equal(3, byFuzzy.Solution.Alternatives.Count());
        Assert.Equal(3, byCrisp.Solution.Alternatives.Count());
    }

    // The defuzzified pipeline gives the same scores as the centroids entered by hand.
    [Fact]
    public void Defuzzify_MatchesCrispProblemOfCentroids()
    {
        var built = new PipelineBuilder<double>()
            .ApplyFuzzyData(problem => problem
                .WithMatrix(new[,] { { "Good", "Fair" }, { "Medium Good", "Very Good" } }, Ratings)
                .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight("High", Weights))
                .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight("Medium", Weights)))
            .Build();
        Assert.True(built.IsSuccess(out var fuzzy));
        Assert.True(fuzzy
            .Defuzzify(DefuzzificationMethod.Centroid)
            .ApplyNormalizationStep(n => n.WithMethod(NormalizationMethod.Vector))
            .Build()
            .IsSuccess(out var defuzzified));

        // Centroids: Good (7, 9, 10) = 26/3, Fair (3, 5, 7) = 5, Medium Good (5, 7, 9) = 7, Very Good (9, 10, 10) = 29/3.
        // Weights: High (0.7, 0.9, 1) = 2.6/3, Medium (0.3, 0.5, 0.7) = 0.5, normalized by their sum.
        double high = 2.6 / 3, medium = 0.5;
        Assert.True(new PipelineBuilder<double>()
            .ApplyCrispData(problem => problem
                .WithMatrix(new[,] { { 26.0 / 3, 5.0 }, { 7.0, 29.0 / 3 } })
                .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(high / (high + medium)))
                .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight(medium / (high + medium))))
            .ApplyNormalizationStep(n => n.WithMethod(NormalizationMethod.Vector))
            .Build()
            .IsSuccess(out var byHand));

        var topsis = new TopsisMethodBuilder<double>().Build();
        Assert.True(defuzzified.Execute(topsis).IsSuccess(out var a));
        Assert.True(byHand.Execute(topsis).IsSuccess(out var b));
        Assert.Equal(b.Solution.BestAlternativeIndex, a.Solution.BestAlternativeIndex);
        Assert.Equal(
            b.Solution.Alternatives.Select(x => x.Score),
            a.Solution.Alternatives.Select(x => x.Score),
            (x, y) => Math.Abs(x - y) < 1e-12);
    }
}
