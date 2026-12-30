using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Fuzzy.Abstractions;
using McdaToolkit.Fuzzy.Pipeline;
using McdaToolkit.Pipeline;
using McdaToolkit.Pipeline.Steps;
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
        var built = new PipelineBuilder<double>()
            .ApplyFuzzyData(p => p
                .WithMatrix(new[,] { { new TriangularFuzzyNumber<double>(1, 2, 3) }, { new TriangularFuzzyNumber<double>(2, 3, 4) } })
                .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1.0)))
            .Build();

        Assert.True(built.IsSuccess(out var executor));
        Assert.True(executor.Execute(new CountMethod()).IsSuccess(out var solved));
        Assert.Equal(2, solved.Solution.Alternatives);
    }

    private sealed class DropLastAlternativeStep : IPreProcessingStep<FuzzyMcdaProblem<double>, double>
    {
        public Result<FuzzyMcdaProblem<double>> Execute(FuzzyMcdaProblem<double> problem)
        {
            var data = new TriangularFuzzyNumber<double>[problem.Data.GetLength(0) - 1, problem.Data.GetLength(1)];
            for (int i = 0; i < data.GetLength(0); i++)
            for (int j = 0; j < data.GetLength(1); j++)
                data[i, j] = problem.Data[i, j];
            return Result.Success(new FuzzyMcdaProblem<double>(data, problem.Criteria));
        }
    }

    private sealed class FailingStep : IPreProcessingStep<FuzzyMcdaProblem<double>, double>
    {
        public Result<FuzzyMcdaProblem<double>> Execute(FuzzyMcdaProblem<double> problem)
            => Result.Failure<FuzzyMcdaProblem<double>>("step failed");
    }

    private static AppliedFuzzyPipelineBuilder<double> ThreeAlternatives()
        => new PipelineBuilder<double>()
            .ApplyFuzzyData(p => p
                .WithMatrix(new[,]
                {
                    { new TriangularFuzzyNumber<double>(1, 2, 3) },
                    { new TriangularFuzzyNumber<double>(2, 3, 4) },
                    { new TriangularFuzzyNumber<double>(3, 4, 5) },
                })
                .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1.0)));

    [Fact]
    public void Execute_PassesStepOutputToMethod()
    {
        var built = ThreeAlternatives()
            .AddProcessingStep(new DropLastAlternativeStep())
            .AddProcessingStep(new DropLastAlternativeStep())
            .Build();

        Assert.True(built.IsSuccess(out var executor));
        Assert.True(executor.Execute(new CountMethod()).IsSuccess(out var solved));
        Assert.Equal(1, solved.Solution.Alternatives);
    }

    [Fact]
    public void Execute_StopsAtFailingStep()
    {
        var built = ThreeAlternatives()
            .AddProcessingStep(new FailingStep())
            .Build();

        Assert.True(built.IsSuccess(out var executor));
        var result = executor.Execute(new CountMethod());
        Assert.True(result.IsFailure());
        Assert.Equal("step failed", Assert.Single(result.Errors).Message);
    }

    [Fact]
    public void Build_ReturnsValidationErrors()
    {
        var built = new PipelineBuilder<double>()
            .ApplyFuzzyData(p => p.AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight(1.0)))
            .Build();

        Assert.True(built.IsFailure());
        Assert.IsType<NullMatrixDataError>(Assert.Single(built.Errors));
    }
}
