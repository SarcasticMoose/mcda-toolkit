using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Pipeline.Steps;

namespace McdaToolkit.Pipeline;

/// <summary>
/// Represents the pipeline builder stage that becomes available after a decision problem
/// of type <typeparamref name="TProblem"/> has been configured with input data.
/// Holds the problem, or the errors found while validating it, and the processing steps.
/// </summary>
/// <typeparam name="TProblem">Type of decision problem the pipeline runs.</typeparam>
/// <typeparam name="T">Floating-point numeric type used by the decision problem.</typeparam>
public abstract class AppliedPipelineBuilder<TProblem, T>
    where TProblem : IMcdaProblem<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private readonly List<IPreProcessingStep<TProblem, T>> _steps = [];
    private readonly Result<TProblem> _problem;

    private protected AppliedPipelineBuilder(Result<TProblem> problem)
    {
        _problem = problem;
    }

    private protected void AddStep(IPreProcessingStep<TProblem, T> step) => _steps.Add(step);

    /// <summary>
    /// Creates the executor with <paramref name="create"/> from the validated problem and the steps,
    /// or returns the validation errors.
    /// </summary>
    private protected Result<TExecutor> BuildExecutor<TExecutor>(
        Func<IReadOnlyList<IPreProcessingStep<TProblem, T>>, TProblem, TExecutor> create)
        where TExecutor : PipelineExecutor<TProblem, T>
        => _problem.IsSuccess(out var problem)
            ? Result.Success(create([.. _steps], problem))
            : _problem.AsFailure<TExecutor>();
}
