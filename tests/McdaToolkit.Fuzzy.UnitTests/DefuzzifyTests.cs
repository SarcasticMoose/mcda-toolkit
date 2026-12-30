using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Fuzzy.Defuzzification;
using McdaToolkit.Fuzzy.Pipeline;
using McdaToolkit.Pipeline;
using McdaToolkit.Validation.Errors;

namespace McdaToolkit.Fuzzy.UnitTests;

public class DefuzzifyTests
{
    private sealed record ProblemResult(CrispMcdaProblem<double> Problem) : IMcdaResult<double>;

    /// <summary>Returns the crisp problem it receives, so the tests can inspect it.</summary>
    private sealed class CaptureMethod : ICrispMcdaMethod<double, ProblemResult>
    {
        public ProblemResult Execute(CrispMcdaProblem<double> problem) => new(problem);
    }

    private static FuzzyPipelineExecutor<double> Executor(params TriangularFuzzyNumber<double>[] weights)
    {
        var built = new PipelineBuilder<double>()
            .ApplyFuzzyData(p =>
            {
                p.WithMatrix(new TriangularFuzzyNumber<double>[,]
                {
                    { new(1, 2, 6), new(3, 4, 5) },
                    { new(2, 5, 8), new(1, 1, 1) },
                });
                p.AddCriterion(c => c.WithName("Quality").WithType(CriterionType.Benefit).WithWeight(weights[0]));
                p.AddCriterion(c => c.WithName("Price").WithType(CriterionType.Cost).WithWeight(weights[1]));
            })
            .Build();

        Assert.True(built.IsSuccess(out var executor));
        return executor;
    }

    private static CrispMcdaProblem<double> Defuzzified(FuzzyPipelineExecutor<double> executor, DefuzzificationMethod method)
    {
        Assert.True(executor.Defuzzify(method).Build().IsSuccess(out var crisp));
        Assert.True(crisp.Execute(new CaptureMethod()).IsSuccess(out var solved));
        return solved.Solution.Problem;
    }

    [Fact]
    public void Centroid_DefuzzifiesRatingsAndNormalizesWeights()
    {
        var problem = Defuzzified(Executor(new(0.1, 0.2, 0.3), new(0.5, 0.6, 0.7)), DefuzzificationMethod.Centroid);

        Assert.Equal(3.0, problem.Data[0, 0], 1e-12);
        Assert.Equal(4.0, problem.Data[0, 1], 1e-12);
        Assert.Equal(5.0, problem.Data[1, 0], 1e-12);
        Assert.Equal(1.0, problem.Data[1, 1], 1e-12);

        // Centroids 0.2 and 0.6, divided by their sum 0.8.
        Assert.Equal(0.25, problem.Criteria[0].Weight, 1e-12);
        Assert.Equal(0.75, problem.Criteria[1].Weight, 1e-12);
    }

    [Fact]
    public void GradedMean_WeighsMiddleValueMost()
    {
        var problem = Defuzzified(Executor(new(0, 0.5, 1), new(0, 0.5, 1)), DefuzzificationMethod.GradedMean);

        Assert.Equal((1 + 4 * 2 + 6) / 6.0, problem.Data[0, 0], 1e-12);
        Assert.Equal((2 + 4 * 5 + 8) / 6.0, problem.Data[1, 0], 1e-12);
        Assert.Equal(0.5, problem.Criteria[0].Weight, 1e-12);
        Assert.Equal(0.5, problem.Criteria[1].Weight, 1e-12);
    }

    [Fact]
    public void KeepsCriterionNamesAndTypes()
    {
        var problem = Defuzzified(Executor(new(0.5, 0.5, 0.5), new(0.5, 0.5, 0.5)), DefuzzificationMethod.Centroid);

        Assert.Equal("Quality", problem.Criteria[0].Name);
        Assert.Equal(CriterionType.Benefit, problem.Criteria[0].Type);
        Assert.Equal("Price", problem.Criteria[1].Name);
        Assert.Equal(CriterionType.Cost, problem.Criteria[1].Type);
    }

    [Fact]
    public void Build_Fails_WhenEveryWeightIsZero()
    {
        var built = Executor(new(0, 0, 0), new(0, 0, 0)).Defuzzify(DefuzzificationMethod.Centroid).Build();

        Assert.True(built.IsFailure());
        Assert.IsType<WeightNotSumToOneError>(Assert.Single(built.Errors));
    }

    [Fact]
    public void Defuzzify_Throws_ForUnknownMethod()
    {
        var executor = Executor(new(0.5, 0.5, 0.5), new(0.5, 0.5, 0.5));

        Assert.Throws<ArgumentOutOfRangeException>(() => executor.Defuzzify((DefuzzificationMethod)42));
    }
}
