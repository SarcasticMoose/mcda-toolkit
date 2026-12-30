using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Fuzzy.Abstractions;
using McdaToolkit.Fuzzy.Pipeline;
using McdaToolkit.Validation.Errors;

namespace McdaToolkit.Fuzzy.UnitTests;

public class FuzzyPipelineTests
{
    private sealed record CountResult(int Alternatives) : IMcdaResult<double>;

    private sealed class CountMethod : IFuzzyMcdaMethod<double, CountResult>
    {
        public CountResult Execute(FuzzyMcdaProblem<double> problem) => new(problem.Data.GetLength(0));
    }

    [Fact]
    public void Execute_RunsMethodOnValidatedProblem()
    {
        var built = new FuzzyPipelineBuilder<double>()
            .ApplyData(p => p
                .WithMatrix(new[,] { { new TriangularFuzzyNumber<double>(1, 2, 3) }, { new TriangularFuzzyNumber<double>(2, 3, 4) } })
                .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1.0)))
            .Build();

        Assert.True(built.IsSuccess(out var executor));
        Assert.True(executor.Execute(new CountMethod()).IsSuccess(out var solved));
        Assert.Equal(2, solved.Solution.Alternatives);
    }

    [Fact]
    public void Build_ReturnsValidationErrors()
    {
        var built = new FuzzyPipelineBuilder<double>()
            .ApplyData(p => p.AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1.0)))
            .Build();

        Assert.True(built.IsFailure());
        Assert.IsType<NullMatrixDataError>(Assert.Single(built.Errors));
    }
}
