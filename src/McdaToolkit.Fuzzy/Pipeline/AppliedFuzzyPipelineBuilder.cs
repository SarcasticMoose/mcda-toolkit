using System.Numerics;
using LightResults;
using McdaToolkit.Pipeline;
using McdaToolkit.Pipeline.Steps;

namespace McdaToolkit.Fuzzy.Pipeline;

/// <summary>
/// The pipeline builder stage that becomes available after a fuzzy decision problem has been configured.
/// Creates a validated <see cref="FuzzyPipelineExecutor{T}"/>.
/// </summary>
public class AppliedFuzzyPipelineBuilder<T> : AppliedPipelineBuilder<FuzzyMcdaProblem<T>, T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal AppliedFuzzyPipelineBuilder(Result<FuzzyMcdaProblem<T>> problem)
        : base(problem)
    {
    }

    /// <summary>Adds a processing step that works on the fuzzy problem.</summary>
    internal AppliedFuzzyPipelineBuilder<T> AddProcessingStep(IPreProcessingStep<FuzzyMcdaProblem<T>, T> step)
    {
        AddStep(step);
        return this;
    }

    /// <summary>
    /// Returns the executor for the configured problem, or a failure listing every validation error,
    /// including linguistic terms the scales do not define.
    /// </summary>
    public Result<FuzzyPipelineExecutor<T>> Build()
        => BuildExecutor((steps, problem) => new FuzzyPipelineExecutor<T>(steps, problem));
}
