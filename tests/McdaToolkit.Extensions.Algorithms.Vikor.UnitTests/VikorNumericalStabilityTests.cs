using McdaToolkit.Core;
using McdaToolkit.Core.Builders;
using McdaToolkit.Extensions.Algorithms.Vikor.Result;

namespace McdaToolkit.Extensions.Algorithms.Vikor.UnitTests;

public class VikorNumericalStabilityTests
{
    private static VikorMethodResult<double> Execute(double[,] matrix, double[] weights, double v = 0.5)
    {
        var builder = new CrispMcdaProblemBuilder<double>().WithMatrix(matrix);
        foreach (var weight in weights)
        {
            builder.AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(weight));
        }

        var parameters = new VikorMethodParametersBuilder<double>().WithV(v).Build();
        return new VikorMethod<double>(parameters).Execute(builder.Build());
    }

    private static void AssertAllFinite(VikorMethodResult<double> result) =>
        Assert.All(result.Alternatives, a =>
        {
            Assert.True(double.IsFinite(a.S));
            Assert.True(double.IsFinite(a.R));
            Assert.True(double.IsFinite(a.Q));
        });

    [Fact]
    public void Execute_ConstantCriterion_IsIgnoredInsteadOfProducingNaN()
    {
        // Second criterion has the same value for every alternative: f* − f⁻ = 0.
        var result = Execute(new[,] { { 1.0, 5.0 }, { 2.0, 5.0 }, { 3.0, 5.0 } }, [0.5, 0.5]);

        AssertAllFinite(result);
        Assert.Collection(
            result.Alternatives,
            a => { Assert.Equal(0.5, a.S, 1e-12); Assert.Equal(0.5, a.R, 1e-12); Assert.Equal(1.0, a.Q, 1e-12); },
            a => { Assert.Equal(0.25, a.S, 1e-12); Assert.Equal(0.25, a.R, 1e-12); Assert.Equal(0.5, a.Q, 1e-12); },
            a => { Assert.Equal(0.0, a.S, 1e-12); Assert.Equal(0.0, a.R, 1e-12); Assert.Equal(0.0, a.Q, 1e-12); });
        Assert.Equal(3, result.BestAlternativeIndex);
        Assert.Equal([3], result.CompromiseSetIndices);
    }

    [Fact]
    public void Execute_NearlyConstantCriterion_WithinRoundingNoise_IsIgnored()
    {
        // Second criterion differs by 1 ulp only; it must not decide the ranking.
        var result = Execute(new[,] { { 1.0, 1.0 }, { 2.0, 1.0 + 2.2e-16 }, { 3.0, 1.0 } }, [0.5, 0.5]);

        AssertAllFinite(result);
        Assert.Equal(3, result.BestAlternativeIndex);
        Assert.Equal([3], result.CompromiseSetIndices);
    }

    [Fact]
    public void Execute_AllSAndREqual_ReturnsZeroQInsteadOfNaN()
    {
        var result = Execute(new[,] { { 1.0, 0.0 }, { 0.0, 1.0 } }, [0.5, 0.5]);

        AssertAllFinite(result);
        Assert.All(result.Alternatives, a => Assert.Equal(0.0, a.Q));
        Assert.Null(result.BestAlternativeIndex);
        Assert.Equal([1, 2], result.CompromiseSetIndices);
    }

    [Fact]
    public void Execute_IdenticalAlternatives_ReturnsFiniteValuesAndFullCompromiseSet()
    {
        var result = Execute(new[,] { { 1.0, 2.0 }, { 1.0, 2.0 }, { 1.0, 2.0 } }, [0.5, 0.5]);

        AssertAllFinite(result);
        Assert.All(result.Alternatives, a =>
        {
            Assert.Equal(0.0, a.S);
            Assert.Equal(0.0, a.R);
            Assert.Equal(0.0, a.Q);
        });
        Assert.Null(result.BestAlternativeIndex);
        Assert.Equal([1, 2, 3], result.CompromiseSetIndices);
    }

    [Fact]
    public void Execute_SingleAlternative_ThrowsDescriptiveException()
    {
        var ex = Assert.Throws<ArgumentException>(() => Execute(new[,] { { 1.0, 2.0 } }, [0.5, 0.5]));

        Assert.Contains("at least 2 alternatives", ex.Message);
    }

    public static TheoryData<int, double, double> EquallySpacedAlternatives()
    {
        var data = new TheoryData<int, double, double>();
        var random = new Random(42);
        for (int i = 0; i < 300; i++)
        {
            data.Add(random.Next(3, 12), random.NextDouble() * 100, random.NextDouble() * 10 + 0.01);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(EquallySpacedAlternatives))]
    public void Execute_QGapExactlyEqualToDQ_IsNotFlippedByRoundingErrors(int count, double offset, double step)
    {
        // Equally spaced alternatives on one criterion, L2-normalized like the pipeline does.
        // In exact arithmetic Q(a⁽²⁾) − Q(a⁽¹⁾) = 1/(m − 1) = DQ, so the best alternative is unique.
        var values = Enumerable.Range(0, count).Select(i => offset + i * step).ToArray();
        var norm = Math.Sqrt(values.Sum(x => x * x));
        var matrix = new double[count, 1];
        for (int i = 0; i < count; i++)
        {
            matrix[i, 0] = values[i] / norm;
        }

        var result = Execute(matrix, [1.0]);

        Assert.Equal(count, result.BestAlternativeIndex);
        Assert.Equal([count], result.CompromiseSetIndices);
    }

    [Fact]
    public void Execute_AcceptableAdvantageWithoutStability_ReturnsTwoBestAlternatives()
    {
        // Alternative 1 has the lowest Q with a margin ≥ DQ, but it is neither the best by S nor by R.
        var matrix = new[,]
        {
            { 7.0, 2.0, 6.0, 3.0 },
            { 2.0, 1.0, 3.0, 3.0 },
            { 1.0, 2.0, 0.0, 6.0 },
            { 3.0, 2.0, 2.0, 4.0 },
            { 0.0, 8.0, 4.0, 6.0 },
            { 1.0, 8.0, 0.0, 8.0 },
        };

        var result = Execute(matrix, [8.0 / 18, 4.0 / 18, 1.0 / 18, 5.0 / 18]);

        Assert.Null(result.BestAlternativeIndex);
        Assert.Equal([1, 4], result.CompromiseSetIndices);
    }

    [Fact]
    public void Execute_BestAlternativeIndex_IsOneBased()
    {
        var result = Execute(new[,] { { 0.0, 0.0 }, { 1.0, 1.0 }, { 0.5, 0.5 } }, [0.5, 0.5]);

        Assert.Equal(2, result.BestAlternativeIndex);
        Assert.Equal([2], result.CompromiseSetIndices);
    }

    [Fact]
    public void Execute_WorksForFloat_WithConstantCriterion()
    {
        var problem = new CrispMcdaProblemBuilder<float>()
            .WithMatrix(new[,] { { 1f, 5f }, { 2f, 5f }, { 3f, 5f } })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5f))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5f))
            .Build();

        var parameters = new VikorMethodParametersBuilder<float>().WithV(0.5f).Build();
        var result = new VikorMethod<float>(parameters).Execute(problem);

        Assert.All(result.Alternatives, a => Assert.True(float.IsFinite(a.Q)));
        Assert.Equal(3, result.BestAlternativeIndex);
    }
}
