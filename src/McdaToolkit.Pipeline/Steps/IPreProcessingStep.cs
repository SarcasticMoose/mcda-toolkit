using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;

namespace McdaToolkit.Pipeline.Steps;

/// <summary>Represents a single pre-processing step in an MCDA pipeline that works on <typeparamref name="TProblem"/>.</summary>
public interface IPreProcessingStep<TProblem, T> : IPipelineStep<T>
    where TProblem : IMcdaProblem<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>Applies the pre-processing transformation to the given problem and returns the modified result.</summary>
    Result<TProblem> Execute(TProblem problem);
}
