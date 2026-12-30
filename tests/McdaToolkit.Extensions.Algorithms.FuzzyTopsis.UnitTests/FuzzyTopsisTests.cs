using McdaToolkit.Core;
using McdaToolkit.Extensions.Algorithms.FuzzyTopsis.Result;
using McdaToolkit.Fuzzy;
using McdaToolkit.Fuzzy.Builders;

namespace McdaToolkit.Extensions.Algorithms.FuzzyTopsis.UnitTests;

public class FuzzyTopsisTests
{
    private static TriangularFuzzyNumber<double> Tfn(double l, double m, double u) => new(l, m, u);

    private static FuzzyMcdaProblem<T> Build<T>(FuzzyMcdaProblemBuilder<T> builder)
        where T : struct, System.Numerics.IFloatingPointIeee754<T>
    {
        var result = builder.Build();
        Assert.True(result.IsSuccess(out var problem), string.Join(", ", result.Errors));
        return problem;
    }

    private static FuzzyMcdaProblemBuilder<double> Example(double benefitScale = 1, double costScale = 1)
    {
        TriangularFuzzyNumber<double> B(double l, double m, double u) => Tfn(l, m, u) * benefitScale;
        TriangularFuzzyNumber<double> C(double l, double m, double u) => Tfn(l, m, u) * costScale;
        return new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(new[,]
            {
                { B(2, 3, 4), C(60, 70, 80), Tfn(0.5, 0.6, 0.7) },
                { B(3, 4, 6), C(50, 55, 65), Tfn(0.4, 0.5, 0.6) },
                { B(1, 2, 3), C(70, 75, 90), Tfn(0.6, 0.7, 0.9) },
            })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(Tfn(0.3, 0.5, 0.7)))
            .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight(Tfn(0.5, 0.7, 0.9)))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(Tfn(0.1, 0.2, 0.4)));
    }

    // Expected values computed independently (Python, straight from the formulas in Chen, 2000).
    [Fact]
    public void Execute_ReturnsExpectedDistancesAndScores()
    {
        var result = new FuzzyTopsisMethod<double>().Execute(Build(Example()));

        Assert.Equal(2, result.BestAlternativeIndex);
        Assert.Collection(
            result.Alternatives,
            a => AssertAlternative(a, 2.0949328972, 1.0599014606, 0.3359610491),
            a => AssertAlternative(a, 1.9282822090, 1.2986951690, 0.4024494184),
            a => AssertAlternative(a, 2.1833345771, 0.9622960447, 0.3059151440));
    }

    [Theory]
    [InlineData(1e-300, 1e300)]
    [InlineData(1e300, 1e-300)]
    [InlineData(1e-150, 1e-150)]
    public void Execute_IsInvariantToScaleOfColumns(double benefitScale, double costScale)
    {
        var expected = new FuzzyTopsisMethod<double>().Execute(Build(Example())).Alternatives.Select(a => a.Score);
        var scaled = new FuzzyTopsisMethod<double>().Execute(Build(Example(benefitScale, costScale))).Alternatives.Select(a => a.Score);

        Assert.Equal(expected, scaled, (x, y) => Math.Abs(x - y) < 1e-12);
    }

    // With crisp numbers D+ + D− = n and CC = Σ wⱼ rⱼ / n, where r is the linear normalization.
    [Fact]
    public void Execute_ReducesToWeightedSumOverCriteriaCount_ForCrispNumbers()
    {
        var problem = Build(new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(new[,]
            {
                { Tfn(4, 4, 4), Tfn(2, 2, 2) },
                { Tfn(2, 2, 2), Tfn(4, 4, 4) },
                { Tfn(3, 3, 3), Tfn(1, 1, 1) },
            })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.6))
            .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight(0.4)));

        var result = new FuzzyTopsisMethod<double>().Execute(problem);

        Assert.Equal(3, result.BestAlternativeIndex);
        Assert.Collection(
            result.Alternatives,
            a => AssertAlternative(a, 1.2, 0.8, (0.6 * 1 + 0.4 * 0.5) / 2),
            a => AssertAlternative(a, 1.6, 0.4, (0.6 * 0.5 + 0.4 * 0.25) / 2),
            a => AssertAlternative(a, 1.15, 0.85, (0.6 * 0.75 + 0.4 * 1) / 2));
    }

    [Fact]
    public void Execute_ReturnsFirstAlternative_WhenScoresAreTied()
    {
        var problem = Build(new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(new[,]
            {
                { Tfn(1, 2, 3), Tfn(3, 4, 5) },
                { Tfn(3, 4, 5), Tfn(1, 2, 3) },
            })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(Tfn(0.2, 0.5, 0.8)))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(Tfn(0.2, 0.5, 0.8))));

        var result = new FuzzyTopsisMethod<double>().Execute(problem);

        Assert.Equal(1, result.BestAlternativeIndex);
        var scores = result.Alternatives.Select(a => a.Score).ToArray();
        Assert.Equal(scores[0], scores[1], 14);
    }

    [Fact]
    public void Execute_ReturnsWorstScore_ForZeroWeights()
    {
        var problem = Build(new FuzzyMcdaProblemBuilder<double>()
            .WithMatrix(new[,] { { Tfn(1, 2, 3) }, { Tfn(2, 3, 4) } })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.0)));

        var result = new FuzzyTopsisMethod<double>().Execute(problem);

        Assert.Equal(1, result.BestAlternativeIndex);
        Assert.All(result.Alternatives, a => AssertAlternative(a, 1, 0, 0));
    }

    [Fact]
    public void Execute_SupportsFloat()
    {
        var problem = Build(new FuzzyMcdaProblemBuilder<float>()
            .WithMatrix(new TriangularFuzzyNumber<float>[,]
            {
                { new(2, 3, 4), new(60, 70, 80), new(0.5f, 0.6f, 0.7f) },
                { new(3, 4, 6), new(50, 55, 65), new(0.4f, 0.5f, 0.6f) },
                { new(1, 2, 3), new(70, 75, 90), new(0.6f, 0.7f, 0.9f) },
            })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(new TriangularFuzzyNumber<float>(0.3f, 0.5f, 0.7f)))
            .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight(new TriangularFuzzyNumber<float>(0.5f, 0.7f, 0.9f)))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(new TriangularFuzzyNumber<float>(0.1f, 0.2f, 0.4f))));

        var result = new FuzzyTopsisMethod<float>().Execute(problem);

        Assert.Equal(2, result.BestAlternativeIndex);
        Assert.Collection(
            result.Alternatives,
            a => Assert.Equal(0.3359610491f, a.Score, 1e-5f),
            a => Assert.Equal(0.4024494184f, a.Score, 1e-5f),
            a => Assert.Equal(0.3059151440f, a.Score, 1e-5f));
    }

    private static void AssertAlternative(FuzzyTopsisMethodAlternativeResult<double> a, double dPlus, double dMinus, double score)
    {
        Assert.Equal(dPlus, a.DistanceToIdeal, 1e-9);
        Assert.Equal(dMinus, a.DistanceToAntiIdeal, 1e-9);
        Assert.Equal(score, a.Score, 1e-9);
    }
}
