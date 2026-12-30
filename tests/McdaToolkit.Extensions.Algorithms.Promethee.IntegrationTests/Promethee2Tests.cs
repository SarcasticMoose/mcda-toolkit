using McdaToolkit.Core;
using McdaToolkit.Extensions.Algorithms.Promethee.Result;
using McdaToolkit.Normalization;
using McdaToolkit.Normalization.Steps;
using McdaToolkit.Pipeline;

namespace McdaToolkit.Extensions.Algorithms.Promethee.IntegrationTests;

public class Promethee2Tests
{
    private static readonly double[,] Matrix =
    {
        { 1900, 0.83, 24, 3.5, 8.5, 3, 4, 30, 4, 1 },
        { 2200, 0.77, 22, 3, 7.5, 1, 5, 14, 3, 1 },
        { 1300, 0.67, 20, 3, 5, 0, 4, 7, 3, 1 },
        { 1800, 0.74, 20, 4, 10, 0, 5, 14, 4, 3 },
    };

    private static readonly double[] Weights = [0.2122, 0.1678, 0.0633, 0.0345, 0.1123, 0.0798, 0.0112, 0.0860, 0.1584, 0.0745];

    private static Promethee2MethodResult<double> Run(Promethee2MethodBuilder<double> builder)
    {
        var built = new PipelineBuilder<double>()
            .ApplyCrispData(problem =>
            {
                problem.WithMatrix(Matrix);
                for (int j = 0; j < Weights.Length; j++)
                {
                    var type = j == 0 ? CriterionType.Cost : CriterionType.Benefit;
                    var weight = Weights[j];
                    problem.AddCriterion(c => c.WithName($"C{j + 1}").WithType(type).WithWeight(weight));
                }
            })
            .ApplyNormalizationStep(configure => configure.WithMethod(NormalizationMethod.MinMax))
            .Build();

        Assert.True(built.IsSuccess(out var executor));
        var result = executor.Execute(builder.Build());
        Assert.True(result.IsSuccess(out var solved));
        return solved.Solution;
    }

    [Fact]
    public void Execute_WithUsualFunction_ReturnsExpectedFlows()
    {
        var result = Run(new Promethee2MethodBuilder<double>());

        Assert.Equal(1, result.BestAlternativeIndex);
        Assert.Collection(
            result.Alternatives,
            a => { Assert.Equal(0.6711, a.PositiveFlow, 1e-12); Assert.Equal(0.2227, a.NegativeFlow, 1e-12); Assert.Equal(0.4484, a.NetFlow, 1e-12); },
            a => { Assert.Equal(0.2808333333, a.PositiveFlow, 1e-9); Assert.Equal(0.5728, a.NegativeFlow, 1e-12); Assert.Equal(-0.2919666667, a.NetFlow, 1e-9); },
            a => { Assert.Equal(0.2122, a.PositiveFlow, 1e-12); Assert.Equal(0.6224, a.NegativeFlow, 1e-12); Assert.Equal(-0.4102, a.NetFlow, 1e-12); },
            a => { Assert.Equal(0.5604333333, a.PositiveFlow, 1e-9); Assert.Equal(0.3066666667, a.NegativeFlow, 1e-9); Assert.Equal(0.2537666667, a.NetFlow, 1e-9); });
    }

    [Fact]
    public void Execute_WithPerCriterionFunctions_ReturnsExpectedFlows()
    {
        var builder = new Promethee2MethodBuilder<double>();
        for (int j = 0; j < Weights.Length; j++)
        {
            switch (j % 5)
            {
                case 0: builder.WithPreferenceFunction(j, f => f.VShape(0.5)); break;
                case 1: builder.WithPreferenceFunction(j, f => f.Linear(0.1, 0.6)); break;
                case 2: builder.WithPreferenceFunction(j, f => f.Level(0.2, 0.6)); break;
                case 3: builder.WithPreferenceFunction(j, f => f.UShape(0.3)); break;
                default: builder.WithPreferenceFunction(j, f => f.Gaussian(0.4)); break;
            }
        }

        var result = Run(builder);

        Assert.Equal(1, result.BestAlternativeIndex);
        Assert.Collection(
            result.Alternatives,
            a => { Assert.Equal(0.5664768954, a.PositiveFlow, 1e-9); Assert.Equal(0.1383379222, a.NegativeFlow, 1e-9); Assert.Equal(0.4281389732, a.NetFlow, 1e-9); },
            a => { Assert.Equal(0.1643834378, a.PositiveFlow, 1e-9); Assert.Equal(0.4543788329, a.NegativeFlow, 1e-9); Assert.Equal(-0.2899953951, a.NetFlow, 1e-9); },
            a => { Assert.Equal(0.2122, a.PositiveFlow, 1e-9); Assert.Equal(0.5281687720, a.NegativeFlow, 1e-9); Assert.Equal(-0.3159687720, a.NetFlow, 1e-9); },
            a => { Assert.Equal(0.4147351939, a.PositiveFlow, 1e-9); Assert.Equal(0.2369100000, a.NegativeFlow, 1e-9); Assert.Equal(0.1778251939, a.NetFlow, 1e-9); });
    }
}
