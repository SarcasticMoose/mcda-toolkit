using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Builders;
using McdaToolkit.Validation;

namespace McdaToolkit.Pipeline;

/// <summary>Extension methods that start a crisp problem in the MCDA pipeline.</summary>
public static class CrispPipelineBuilderExtensions
{
    private static readonly ICrispInputValidation Validation = new CrispInputValidation();

    /// <summary>
    /// Sets the crisp decision matrix and criteria, transitioning to the processing configuration phase.
    /// The problem is validated here; the errors are returned by <see cref="AppliedCrispPipelineBuilder{T}.Build"/>.
    /// </summary>
    public static AppliedCrispPipelineBuilder<T> ApplyCrispData<T>(
        this PipelineBuilder<T> builder,
        Action<CrispMcdaProblemBuilder<T>> configure)
        where T : struct, IFloatingPointIeee754<T>
    {
        ArgumentNullException.ThrowIfNull(builder);
        var problemBuilder = new CrispMcdaProblemBuilder<T>();
        configure(problemBuilder);
        var problem = problemBuilder.Build();

        var validation = Validation.Validate(problem.Data?.ToArray(), problem.Criteria?.ToList());
        return new AppliedCrispPipelineBuilder<T>(validation.IsSuccess()
            ? Result.Success(problem)
            : Result.Failure<CrispMcdaProblem<T>>(validation.Errors));
    }
}
