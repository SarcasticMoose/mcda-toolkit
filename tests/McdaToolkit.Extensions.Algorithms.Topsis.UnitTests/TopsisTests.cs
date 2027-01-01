using McdaToolkit.Core;
using McdaToolkit.Core.Builders;

namespace McdaToolkit.Extensions.Algorithms.Topsis.UnitTests;

public class TopsisTests
{
    [Fact]
    public void Execute_ReturnsExpectedScores_ForNormalizedMatrix()
    {
        var matrix = new[,]
        {
            { 0.297044, 0.450988, 0.289430, 0.439375, 0.504433, 0.378148 },
            { 0.396059, 0.300658, 0.434145, 0.659062, 0.403547, 0.0180071 },
            { 0.594089, 0.375823, 0.651217, 0.527250, 0.000000, 0.000000 },
            { 0.495074, 0.450988, 0.217072, 0.307562, 0.100887, 0.738289 },
            { 0.396059, 0.601317, 0.506502, 0.000000, 0.756650, 0.558219 },
        };

        var problem = new CrispMcdaProblemBuilder<double>()
            .WithMatrix(matrix)
            .AddCriterion(c => c.WithName("Weight 1").WithType(CriterionType.Benefit).WithWeight(0.1))
            .AddCriterion(c => c.WithName("Weight 2").WithType(CriterionType.Benefit).WithWeight(0.2))
            .AddCriterion(c => c.WithName("Weight 3").WithType(CriterionType.Benefit).WithWeight(0.1))
            .AddCriterion(c => c.WithName("Weight 4").WithType(CriterionType.Cost).WithWeight(0.2))
            .AddCriterion(c => c.WithName("Weight 5").WithType(CriterionType.Cost).WithWeight(0.1))
            .AddCriterion(c => c.WithName("Weight 6").WithType(CriterionType.Cost).WithWeight(0.3))
            .Build();

        var result = new TopsisMethod<double>().Execute(problem);

        Assert.Equal(4, result.BestAlternativeIndex);
        Assert.Collection(
            result.Alternatives,
            a => AssertAlternative(a, 0.131662, 0.155218, 0.541054),
            a => AssertAlternative(a, 0.228951, 0.140005, 0.379463),
            a => AssertAlternative(a, 0.239813, 0.118798, 0.331271),
            a => AssertAlternative(a, 0.110132, 0.232891, 0.678936),
            a => AssertAlternative(a, 0.144549, 0.195759, 0.575241));
    }

    [Fact]
    public void Execute_ReturnsFirstAlternative_WhenScoresAreTied()
    {
        var problem = new CrispMcdaProblemBuilder<double>()
            .WithMatrix(new[,]
            {
                { 1.0, 0.0 },
                { 0.0, 1.0 },
            })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5))
            .Build();

        var result = new TopsisMethod<double>().Execute(problem);

        Assert.Equal(1, result.BestAlternativeIndex);
        Assert.All(result.Alternatives, a => Assert.Equal(0.5, a.Score, 10));
    }

    [Fact]
    public void Execute_ReturnsFirstAlternative_WhenScoresAreTiedUpToRounding()
    {
        // In exact arithmetic 0.54² + 0.72² = 0.9², so D+ = D− for both alternatives and both scores are 1/2.
        // In double the second score is 5.6e-17 higher; that noise must not decide the best alternative.
        var problem = new CrispMcdaProblemBuilder<double>()
            .WithMatrix(new[,]
            {
                { 0.9, 0.0, 0.0 },
                { 0.0, 0.54, 0.9 * 0.8 },
            })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1.0))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1.0))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1.0))
            .Build();

        var result = new TopsisMethod<double>().Execute(problem);

        Assert.True(result.Alternatives.Last().Score > result.Alternatives.First().Score);
        Assert.Equal(1, result.BestAlternativeIndex);
    }

    [Fact]
    public void Execute_WorksForFloat()
    {
        var problem = new CrispMcdaProblemBuilder<float>()
            .WithMatrix(new[,]
            {
                { 1f, 1f },
                { 0f, 0f },
            })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5f))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5f))
            .Build();

        var result = new TopsisMethod<float>().Execute(problem);

        Assert.Equal(1, result.BestAlternativeIndex);
        Assert.Collection(
            result.Alternatives,
            a => Assert.Equal(1f, a.Score),
            a => Assert.Equal(0f, a.Score));
    }

    [Theory]
    [InlineData(1e20f)]
    [InlineData(1e-25f)]
    public void Execute_DoesNotOverflowOrUnderflow_ForExtremeMagnitudes(float scale)
    {
        // Squaring differences of this magnitude overflows (1e40) or underflows (1e-50) in float.
        var problem = new CrispMcdaProblemBuilder<float>()
            .WithMatrix(new[,]
            {
                { 3f * scale, 1f * scale },
                { 1f * scale, 2f * scale },
                { 2f * scale, 3f * scale },
            })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1f))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1f))
            .Build();

        var result = new TopsisMethod<float>().Execute(problem);

        // Scores are scale-invariant: same as for the unscaled matrix.
        Assert.All(result.Alternatives, a =>
        {
            Assert.True(float.IsFinite(a.DistanceToIdeal));
            Assert.True(float.IsFinite(a.DistanceToAntiIdeal));
            Assert.True(float.IsFinite(a.Score));
        });
        var unscaled = new TopsisMethod<float>().Execute(new CrispMcdaProblemBuilder<float>()
            .WithMatrix(new[,] { { 3f, 1f }, { 1f, 2f }, { 2f, 3f } })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1f))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1f))
            .Build());
        Assert.Equal(
            unscaled.Alternatives.Select(a => a.Score),
            result.Alternatives.Select(a => a.Score),
            (x, y) => Math.Abs(x - y) < 1e-6f);
        Assert.Equal(unscaled.BestAlternativeIndex, result.BestAlternativeIndex);
    }

    [Fact]
    public void Execute_ReturnsNeutralScore_WhenAllAlternativesAreIdentical()
    {
        // D+ = D- = 0 for every alternative; naive formula gives 0/0 = NaN.
        var problem = new CrispMcdaProblemBuilder<double>()
            .WithMatrix(new[,]
            {
                { 0.5, 0.5 },
                { 0.5, 0.5 },
            })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5))
            .Build();

        var result = new TopsisMethod<double>().Execute(problem);

        Assert.Equal(1, result.BestAlternativeIndex);
        Assert.All(result.Alternatives, a =>
        {
            Assert.Equal(0.0, a.DistanceToIdeal);
            Assert.Equal(0.0, a.DistanceToAntiIdeal);
            Assert.Equal(0.5, a.Score);
        });
    }

    private static void AssertAlternative(
        Result.TopsisMethodAlternativeResult<double> actual,
        double distanceToIdeal,
        double distanceToAntiIdeal,
        double score)
    {
        Assert.Equal(distanceToIdeal, actual.DistanceToIdeal, 1e-5);
        Assert.Equal(distanceToAntiIdeal, actual.DistanceToAntiIdeal, 1e-5);
        Assert.Equal(score, actual.Score, 1e-5);
    }
}
