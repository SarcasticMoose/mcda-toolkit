using System.Numerics;
using LightResults;
using McdaToolkit.Core;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Pipeline.Steps;

namespace McdaToolkit.Pipeline;

/// <summary>Executes a pre-built MCDA processing pipeline against a fixed crisp decision problem.</summary>
/// <typeparam name="T">Floating-point numeric type used by the decision problem.</typeparam>
public class CrispPipelineExecutor<T> : PipelineExecutor<CrispMcdaProblem<T>, T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal CrispPipelineExecutor(
        IReadOnlyList<IPreProcessingStep<CrispMcdaProblem<T>, T>> steps,
        CrispMcdaProblem<T> problem)
        : base(steps, problem)
    {
    }
}
