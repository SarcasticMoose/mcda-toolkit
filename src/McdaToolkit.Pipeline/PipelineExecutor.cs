using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Pipeline.Steps;

namespace McdaToolkit.Pipeline;

/// <summary>
/// Executes a pre-built MCDA processing pipeline against a fixed decision problem of type <typeparamref name="TProblem"/>.
/// The same engine runs every kind of problem; <see cref="CrispPipelineExecutor{T}"/> is the one for crisp problems.
/// </summary>
/// <typeparam name="TProblem">Type of decision problem the pipeline runs.</typeparam>
/// <typeparam name="T">Floating-point numeric type used by the decision problem.</typeparam>
public abstract class PipelineExecutor<TProblem, T>
    where TProblem : IMcdaProblem<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private readonly IReadOnlyList<IPreProcessingStep<TProblem, T>> _preProcessingSteps;
    private readonly TProblem _problem;

    private protected PipelineExecutor(
        IReadOnlyList<IPreProcessingStep<TProblem, T>> steps,
        TProblem problem)
    {
        _preProcessingSteps = steps;
        _problem = problem;
    }

    /// <summary>The validated problem the executor was built from, before any step has run.</summary>
    private protected TProblem Problem => _problem;

    /// <summary>Runs all pre-processing steps then executes the given method, returning a ranked result.</summary>
    /// <param name="method">The method to run on the prepared problem.</param>
    /// <param name="options">Options that control execution; the defaults are used when omitted.</param>
    public Result<McdaSolved<T, TMcdaResult>> Execute<TMcdaResult>(
        IMcdaMethod<TProblem, T, TMcdaResult> method,
        ExecutionOptions<T>? options = null)
        where TMcdaResult : IMcdaResult<T>
    {
        var current = _problem;

        foreach (var step in _preProcessingSteps)
        {
            var result = step.Execute(current);
            if (!result.IsSuccess(out var processed))
                return result.AsFailure<McdaSolved<T, TMcdaResult>>();
            current = processed;
        }

        return new McdaSolved<T, TMcdaResult>
        {
            Solution = method.Execute(current)
        };
    }
}
