using System.Numerics;
using McdaToolkit.Pipeline;
using McdaToolkit.Pipeline.Steps;

namespace McdaToolkit.Fuzzy.Pipeline;

/// <summary>Executes a pre-built MCDA processing pipeline against a fixed fuzzy decision problem.</summary>
public class FuzzyPipelineExecutor<T> : PipelineExecutor<FuzzyMcdaProblem<T>, T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal FuzzyPipelineExecutor(
        IReadOnlyList<IPreProcessingStep<FuzzyMcdaProblem<T>, T>> steps,
        FuzzyMcdaProblem<T> problem)
        : base(steps, problem)
    {
    }
}
