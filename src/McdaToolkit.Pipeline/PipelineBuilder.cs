using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Builders;
using McdaToolkit.Validation;

namespace McdaToolkit.Pipeline;

/// <summary>Entry point for building an MCDA processing pipeline. Call <see cref="ApplyData"/> to proceed to the data configuration phase.</summary>
public class PipelineBuilder<T> where T : struct, IFloatingPointIeee754<T>
{
    private readonly ICrispInputValidation _validation = new CrispInputValidation();

    /// <summary>Sets the decision matrix and criteria, transitioning to the processing configuration phase.</summary>
    public AppliedCrispPipelineBuilder<T> ApplyData(Action<CrispMcdaProblemBuilder<T>> configure)
    {
        var builder = new CrispMcdaProblemBuilder<T>();
        configure(builder);
        var problem = builder.Build();

        var validation = _validation.Validate(problem.Data?.ToArray(), problem.Criteria?.ToList());
        return new AppliedCrispPipelineBuilder<T>(validation.IsSuccess()
            ? Result.Success(problem)
            : Result.Failure<CrispMcdaProblem<T>>(validation.Errors));
    }
}
