using McdaToolkit.Core;
using McdaToolkit.Extensions.Algorithms.Vikor.Result;
using McdaToolkit.Normalization;
using McdaToolkit.Normalization.Steps;
using McdaToolkit.Pipeline;

namespace McdaToolkit.Extensions.Algorithms.Vikor.IntegrationTests;

public class VikorNumericalStabilityTests
{
    private static VikorMethodResult<float> Run(float scale)
    {
        var matrix = new[,]
        {
            { 3f * scale, 1f * scale, 5f * scale },
            { 1f * scale, 2f * scale, 5f * scale },
            { 2f * scale, 3f * scale, 5f * scale },
        };

        var built = new PipelineBuilder<float>()
            .ApplyCrispData(problem => problem
                .WithMatrix(matrix)
                .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.4f))
                .AddCriterion(c => c.WithType(CriterionType.Cost).WithWeight(0.4f))
                .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(0.2f)))
            .ApplyNormalizationStep(configure => configure.WithMethod(NormalizationMethod.Vector))
            .Build();

        Assert.True(built.IsSuccess(out var executor));
        var result = executor.Execute(new VikorMethodBuilder<float>().Build());
        Assert.True(result.IsSuccess(out var solved));
        return solved.Solution;
    }

    [Theory]
    [InlineData(1e30f)]  // squares overflow float in vector normalization
    [InlineData(1e-25f)] // squares underflow float in vector normalization
    public void Execute_ExtremeMagnitudesAndConstantCriterion_GivesSameResultAsUnscaled(float scale)
    {
        var expected = Run(1f);
        var actual = Run(scale);

        Assert.All(actual.Alternatives, a => Assert.True(float.IsFinite(a.Q)));
        Assert.Equal(
            expected.Alternatives.Select(a => a.Q),
            actual.Alternatives.Select(a => a.Q),
            (x, y) => Math.Abs(x - y) < 1e-5f);
        Assert.Equal(expected.BestAlternativeIndex, actual.BestAlternativeIndex);
        Assert.Equal(expected.CompromiseSetIndices, actual.CompromiseSetIndices);
    }
}
