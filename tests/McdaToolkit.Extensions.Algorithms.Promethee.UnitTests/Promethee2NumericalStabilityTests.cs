using McdaToolkit.Core;
using McdaToolkit.Core.Builders;
using McdaToolkit.Extensions.Algorithms.Promethee.Preference;
using McdaToolkit.Extensions.Algorithms.Promethee.Result;

namespace McdaToolkit.Extensions.Algorithms.Promethee.UnitTests;

public class Promethee2NumericalStabilityTests
{
    private static Promethee2MethodResult<double> Execute(
        double[,] matrix,
        double[] weights,
        Action<PreferenceFunctionBuilder<double>>? function = null)
        => Promethee2Tests.Execute(matrix, weights, function);

    private static Promethee2MethodResult<float> Execute(float[,] matrix, Action<PreferenceFunctionBuilder<float>> function)
    {
        var builder = new CrispMcdaProblemBuilder<float>().WithMatrix(matrix);
        for (int j = 0; j < matrix.GetLength(1); j++)
        {
            builder.AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1f / matrix.GetLength(1)));
        }
        var method = new Promethee2MethodBuilder<float>().WithPreferenceFunction(function).Build();
        return ((Promethee2Method<float>)method).Execute(builder.Build());
    }

    private static void AssertAllFinite<T>(IEnumerable<Promethee2MethodAlternativeResult<T>> alternatives)
        where T : struct, System.Numerics.IFloatingPointIeee754<T> =>
        Assert.All(alternatives, a =>
        {
            Assert.True(T.IsFinite(a.PositiveFlow));
            Assert.True(T.IsFinite(a.NegativeFlow));
            Assert.True(T.IsFinite(a.NetFlow));
        });

    public static TheoryData<string> AllFunctions() => ["usual", "ushape", "vshape", "level", "linear", "gaussian"];

    private static Action<PreferenceFunctionBuilder<T>> Function<T>(string name, T q, T p)
        where T : struct, System.Numerics.IFloatingPointIeee754<T> => name switch
        {
            "usual" => f => f.Usual(),
            "ushape" => f => f.UShape(q),
            "vshape" => f => f.VShape(p),
            "level" => f => f.Level(q, p),
            "linear" => f => f.Linear(q, p),
            "gaussian" => f => f.Gaussian(p),
            _ => throw new ArgumentOutOfRangeException(nameof(name))
        };

    [Theory]
    [MemberData(nameof(AllFunctions))]
    public void Execute_DifferenceWithinRoundingNoise_IsIndifference(string function)
    {
        // 0.1 + 0.2 = 0.30000000000000004 ≠ 0.3 in double; the first criterion must not decide.
        var result = Execute(new[,] { { 0.1 + 0.2, 0.0 }, { 0.3, 0.0 } }, [0.5, 0.5], Function(function, 0.0, 1e-20));

        Assert.All(result.Alternatives, a =>
        {
            Assert.Equal(0.0, a.PositiveFlow);
            Assert.Equal(0.0, a.NegativeFlow);
            Assert.Equal(0.0, a.NetFlow);
        });
    }

    [Theory]
    [InlineData(1.0)]
    [InlineData(1e-200)]
    [InlineData(1e200)]
    public void Execute_DifferenceEqualToIndifferenceThreshold_IsNotFlippedByRoundingErrors(double scale)
    {
        // 0.7 − 0.4 = 0.29999999999999993 and 0.3 − 0.0 = 0.3 must both count as d = q.
        var matrix = new[,] { { 0.7 * scale, 0.3 * scale }, { 0.4 * scale, 0.0 } };

        var uShape = Execute(matrix, [0.5, 0.5], f => f.UShape(0.3 * scale));
        var level = Execute(matrix, [0.5, 0.5], f => f.Level(0.3 * scale, 0.5 * scale));

        Assert.All(uShape.Alternatives, a => Assert.Equal(0.0, a.NetFlow));
        Assert.All(level.Alternatives, a => Assert.Equal(0.0, a.NetFlow));
    }

    [Theory]
    [MemberData(nameof(AllFunctions))]
    public void Execute_OverflowingDifference_GivesFullPreferenceInsteadOfNaN(string function)
    {
        // double.MaxValue − (−double.MaxValue) overflows to +∞.
        var result = Execute(
            new[,] { { double.MaxValue, 0.0 }, { -double.MaxValue, 0.0 } },
            [0.5, 0.5],
            Function(function, 1.0, 2.0));

        AssertAllFinite(result.Alternatives);
        Assert.Collection(
            result.Alternatives,
            a => Assert.Equal(0.5, a.NetFlow),
            a => Assert.Equal(-0.5, a.NetFlow));
    }

    [Theory]
    [MemberData(nameof(AllFunctions))]
    public void Execute_IdenticalAlternatives_ReturnsZeroFlows(string function)
    {
        var result = Execute(new[,] { { 1.0, 2.0 }, { 1.0, 2.0 }, { 1.0, 2.0 } }, [0.5, 0.5], Function(function, 0.1, 0.5));

        Assert.All(result.Alternatives, a =>
        {
            Assert.Equal(0.0, a.PositiveFlow);
            Assert.Equal(0.0, a.NegativeFlow);
            Assert.Equal(0.0, a.NetFlow);
        });
        Assert.Equal(1, result.BestAlternativeIndex);
    }

    [Fact]
    public void Execute_GaussianWithTinyInflectionPoint_DoesNotProduceNaN()
    {
        // s² = 1e-400 underflows to 0 in double; the naive formula gives d² / 0 = ∞ but 0 / 0 for d = 0.
        var result = Execute(new[,] { { 1e-200, 0.0 }, { 0.0, 1e-200 }, { 0.0, 0.0 } }, [0.5, 0.5], f => f.Gaussian(1e-200));

        AssertAllFinite(result.Alternatives);
        var expected = -double.ExpM1(-0.5) * 0.5; // d / s = 1
        Assert.Collection(
            result.Alternatives,
            a => Assert.Equal(expected, a.PositiveFlow, 1e-15),
            a => Assert.Equal(expected, a.PositiveFlow, 1e-15),
            a => Assert.Equal(0.0, a.PositiveFlow));
    }

    [Fact]
    public void Execute_GaussianWithSmallDifference_KeepsRelativePrecision()
    {
        // 1 − exp(−x) loses every significant digit for x ≈ 1e-20; expm1 keeps them.
        var result = Execute(new[,] { { 1e-10 }, { 0.0 } }, [1.0], f => f.Gaussian(1.0));

        Assert.Equal(5e-21, result.Alternatives.First().PositiveFlow, 1e-35);
    }

    [Theory]
    [InlineData(1e30f)]
    [InlineData(1e-30f)]
    public void Execute_ExtremeMagnitudesForFloat_GiveSameFlowsAsUnscaled(float scale)
    {
        float[,] Scaled(float s) => new[,] { { 3f * s, 1f * s }, { 1f * s, 2f * s }, { 2f * s, 3f * s } };

        var expected = Execute(Scaled(1f), f => f.Linear(0.5f, 1.5f));
        var actual = Execute(Scaled(scale), f => f.Linear(0.5f * scale, 1.5f * scale));

        AssertAllFinite(actual.Alternatives);
        Assert.Equal(
            expected.Alternatives.Select(a => a.NetFlow),
            actual.Alternatives.Select(a => a.NetFlow),
            (x, y) => Math.Abs(x - y) < 1e-6f);
        Assert.Equal(expected.BestAlternativeIndex, actual.BestAlternativeIndex);
    }

    [Fact]
    public void Execute_ManyAlternatives_NetFlowsStayAntisymmetricAndAccurate()
    {
        // 2000 alternatives; with naive summation the error of each flow grows with n.
        var random = new Random(7);
        const int n = 2000;
        var matrix = new double[n, 3];
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                matrix[i, j] = random.NextDouble();
            }
        }

        var result = Execute(matrix, [0.2, 0.3, 0.5], f => f.VShape(0.3));

        AssertAllFinite(result.Alternatives);
        Assert.Equal(0.0, result.Alternatives.Sum(a => a.NetFlow), 1e-12);
        Assert.All(result.Alternatives, a => Assert.Equal(a.PositiveFlow - a.NegativeFlow, a.NetFlow, 1e-15));
    }

    [Fact]
    public void Execute_NetFlowsTiedUpToRounding_ReturnsFirstAlternative()
    {
        // In exact arithmetic both alternatives have the same net flow (0.1·1 + 0.2·1 vs 0.3·1).
        var result = Execute(new[,] { { 1.0, 1.0, 0.0 }, { 0.0, 0.0, 1.0 } }, [0.1, 0.2, 0.3]);

        Assert.Equal(1, result.BestAlternativeIndex);
    }

    [Fact]
    public void Execute_ResultsDoNotDependOnAlternativeOrder()
    {
        var matrix = new[,] { { 0.3, 0.8 }, { 0.9, 0.2 }, { 0.5, 0.5 }, { 0.1, 0.95 } };
        var reversed = new[,] { { 0.1, 0.95 }, { 0.5, 0.5 }, { 0.9, 0.2 }, { 0.3, 0.8 } };

        var forward = Execute(matrix, [0.6, 0.4], f => f.Gaussian(0.2));
        var backward = Execute(reversed, [0.6, 0.4], f => f.Gaussian(0.2));

        Assert.Equal(
            forward.Alternatives.Select(a => a.NetFlow),
            backward.Alternatives.Reverse().Select(a => a.NetFlow),
            (x, y) => Math.Abs(x - y) < 1e-15);
    }
}
