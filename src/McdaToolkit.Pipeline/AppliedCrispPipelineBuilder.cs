using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Pipeline.Steps;

namespace McdaToolkit.Pipeline;

/// <summary>
/// Represents the pipeline builder stage that becomes available after
/// a crisp decision problem has been configured with input data.
/// Allows registering processing steps and creating a validated
/// <see cref="CrispPipelineExecutor{T}"/> instance.
/// </summary>
/// <typeparam name="T">
/// Floating-point numeric type used by the decision problem.
/// </typeparam>
public class AppliedCrispPipelineBuilder<T> : AppliedPipelineBuilder<CrispMcdaProblem<T>, T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal AppliedCrispPipelineBuilder(Result<CrispMcdaProblem<T>> problem)
        : base(problem)
    {
    }

    /// <summary>
    /// Adds a processing step to the execution pipeline.
    /// </summary>
    /// <param name="step">
    /// The processing step to append.
    /// </param>
    /// <returns>
    /// The current builder instance, allowing further pipeline configuration.
    /// </returns>
    internal AppliedCrispPipelineBuilder<T> AddProcessingStep(ICrispPreProcessingStep<T> step)
    {
        AddStep(step);
        return this;
    }

    /// <summary>
    /// Validates the configured decision problem and creates
    /// a <see cref="CrispPipelineExecutor{T}"/> instance.
    /// </summary>
    /// <returns>
    /// A successful result containing the constructed pipeline executor,
    /// or a failure result containing validation errors.
    /// </returns>
    public Result<CrispPipelineExecutor<T>> Build()
        => BuildExecutor((steps, problem) => new CrispPipelineExecutor<T>(steps, problem));
}
