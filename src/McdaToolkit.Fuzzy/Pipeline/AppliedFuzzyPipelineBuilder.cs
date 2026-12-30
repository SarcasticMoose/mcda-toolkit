using System.Numerics;
using LightResults;

namespace McdaToolkit.Fuzzy.Pipeline;

/// <summary>
/// The pipeline builder stage that becomes available after the fuzzy decision problem has been configured.
/// Creates a validated <see cref="FuzzyPipelineExecutor{T}"/>.
/// </summary>
public class AppliedFuzzyPipelineBuilder<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private readonly Result<FuzzyMcdaProblem<T>> _problem;

    internal AppliedFuzzyPipelineBuilder(Result<FuzzyMcdaProblem<T>> problem)
    {
        _problem = problem;
    }

    /// <summary>
    /// Returns the executor for the configured problem, or a failure listing every validation error,
    /// including linguistic terms the scales do not define.
    /// </summary>
    public Result<FuzzyPipelineExecutor<T>> Build()
        => _problem.IsSuccess(out var problem)
            ? Result.Success(new FuzzyPipelineExecutor<T>(problem))
            : _problem.AsFailure<FuzzyPipelineExecutor<T>>();
}
