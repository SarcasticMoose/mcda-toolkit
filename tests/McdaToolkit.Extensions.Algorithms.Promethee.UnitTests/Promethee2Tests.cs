using McdaToolkit.Core;
using McdaToolkit.Core.Builders;
using McdaToolkit.Extensions.Algorithms.Promethee.Preference;
using McdaToolkit.Extensions.Algorithms.Promethee.Result;

namespace McdaToolkit.Extensions.Algorithms.Promethee.UnitTests;

public class Promethee2Tests
{
    private static readonly double[,] NormalizedMatrix =
    {
        { 0.297044, 0.450988, 0.289430, 0.439375, 0.504433, 0.378148 },
        { 0.396059, 0.300658, 0.434145, 0.659062, 0.403547, 0.0180071 },
        { 0.594089, 0.375823, 0.651217, 0.527250, 0.000000, 0.000000 },
        { 0.495074, 0.450988, 0.217072, 0.307562, 0.100887, 0.738289 },
        { 0.396059, 0.601317, 0.506502, 0.000000, 0.756650, 0.558219 },
    };

    private static readonly double[] Weights = [0.1, 0.2, 0.1, 0.2, 0.1, 0.3];

    internal static Promethee2MethodResult<double> Execute(
        double[,] matrix,
        double[] weights,
        Action<PreferenceFunctionBuilder<double>>? defaultFunction = null,
        params (int Index, Action<PreferenceFunctionBuilder<double>> Configure)[] overrides)
    {
        var builder = new CrispMcdaProblemBuilder<double>().WithMatrix(matrix);
        foreach (var weight in weights)
        {
            builder.AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(weight));
        }

        var methodBuilder = new Promethee2MethodBuilder<double>();
        if (defaultFunction is not null)
        {
            methodBuilder.WithPreferenceFunction(defaultFunction);
        }
        foreach (var (index, configure) in overrides)
        {
            methodBuilder.WithPreferenceFunction(index, configure);
        }

        return ((Promethee2Method<double>)methodBuilder.Build()).Execute(builder.Build());
    }

    private static void AssertFlows(
        Promethee2MethodResult<double> result,
        params (double Positive, double Negative, double Net)[] expected)
    {
        Assert.Equal(expected.Length, result.Alternatives.Count);
        foreach (var (actual, exp) in result.Alternatives.Zip(expected))
        {
            Assert.Equal(exp.Positive, actual.PositiveFlow, 1e-9);
            Assert.Equal(exp.Negative, actual.NegativeFlow, 1e-9);
            Assert.Equal(exp.Net, actual.NetFlow, 1e-9);
        }
    }

    [Fact]
    public void Execute_VShape_ReturnsExpectedFlows()
    {
        var result = Execute(NormalizedMatrix, Weights, f => f.VShape(0.2));

        AssertFlows(
            result,
            (0.3609825, 0.4196745, -0.058692),
            (0.2951719125, 0.47774225, -0.1825703375),
            (0.32073375, 0.4398990375, -0.1191652875),
            (0.461018375, 0.341957125, 0.11906125),
            (0.564112625, 0.32274625, 0.241366375));
        Assert.Equal(5, result.BestAlternativeIndex);
    }

    [Fact]
    public void Execute_DifferentFunctionPerCriterion_ReturnsExpectedFlows()
    {
        var result = Execute(
            NormalizedMatrix,
            Weights,
            f => f.Usual(),
            (1, f => f.UShape(0.1)),
            (2, f => f.VShape(0.3)),
            (3, f => f.Level(0.05, 0.2)),
            (4, f => f.Linear(0.05, 0.3)),
            (5, f => f.Gaussian(0.15)));

        AssertFlows(
            result,
            (0.3287916616, 0.4096843133, -0.0808926516),
            (0.2806874837, 0.4748918684, -0.1942043847),
            (0.3051489167, 0.3774268802, -0.0722779636),
            (0.4394009549, 0.3482384167, 0.0911625382),
            (0.5567860677, 0.3005736060, 0.2562124617));
        Assert.Equal(5, result.BestAlternativeIndex);
    }

    [Fact]
    public void Execute_WithoutConfiguration_UsesUsualFunction()
    {
        var configured = Execute(NormalizedMatrix, Weights, f => f.Usual());
        var unconfigured = Execute(NormalizedMatrix, Weights);

        Assert.Equal(configured.Alternatives, unconfigured.Alternatives);
    }

    [Fact]
    public void Execute_NetFlowsSumToZero_AndEqualPositiveMinusNegative()
    {
        var result = Execute(NormalizedMatrix, Weights, f => f.Gaussian(0.1));

        Assert.Equal(0.0, result.Alternatives.Sum(a => a.NetFlow), 1e-15);
        Assert.All(result.Alternatives, a => Assert.Equal(a.PositiveFlow - a.NegativeFlow, a.NetFlow, 1e-15));
    }

    [Fact]
    public void Execute_TiedNetFlows_ReturnsFirstAlternative()
    {
        var result = Execute(new[,] { { 1.0, 0.0 }, { 0.0, 1.0 } }, [0.5, 0.5]);

        Assert.Equal(1, result.BestAlternativeIndex);
        Assert.All(result.Alternatives, a => Assert.Equal(0.0, a.NetFlow));
    }

    [Fact]
    public void Execute_OverrideForMissingCriterion_ThrowsDescriptiveException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            Execute(new[,] { { 1.0, 0.0 }, { 0.0, 1.0 } }, [0.5, 0.5], null, (2, f => f.VShape(0.1))));

        Assert.Contains("criterion index 2", ex.Message);
    }

    [Fact]
    public void Execute_SingleAlternative_ThrowsDescriptiveException()
    {
        var ex = Assert.Throws<ArgumentException>(() => Execute(new[,] { { 1.0, 2.0 } }, [0.5, 0.5]));

        Assert.Contains("at least 2 alternatives", ex.Message);
    }

    [Fact]
    public void Execute_WorksForFloat()
    {
        var problem = new CrispMcdaProblemBuilder<float>()
            .WithMatrix(new[,] { { 0.2f, 0.9f }, { 0.6f, 0.1f }, { 0.4f, 0.4f } })
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5f))
            .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.5f))
            .Build();

        var method = new Promethee2MethodBuilder<float>().WithPreferenceFunction(f => f.VShape(0.5f)).Build();
        var result = ((Promethee2Method<float>)method).Execute(problem);

        // π(1,2) = 0.5·1 = 0.5, π(2,1) = 0.5·0.8 = 0.4, π(1,3) = 0.5·1 = 0.5, π(3,1) = 0.5·0.4 = 0.2,
        // π(2,3) = 0.5·0.4 = 0.2, π(3,2) = 0.5·0.6 = 0.3.
        Assert.Collection(
            result.Alternatives,
            a => { Assert.Equal(0.5f, a.PositiveFlow, 1e-6f); Assert.Equal(0.3f, a.NegativeFlow, 1e-6f); Assert.Equal(0.2f, a.NetFlow, 1e-6f); },
            a => { Assert.Equal(0.3f, a.PositiveFlow, 1e-6f); Assert.Equal(0.4f, a.NegativeFlow, 1e-6f); Assert.Equal(-0.1f, a.NetFlow, 1e-6f); },
            a => { Assert.Equal(0.25f, a.PositiveFlow, 1e-6f); Assert.Equal(0.35f, a.NegativeFlow, 1e-6f); Assert.Equal(-0.1f, a.NetFlow, 1e-6f); });
        Assert.Equal(1, result.BestAlternativeIndex);
    }
}
