using System.Numerics;
using McdaToolkit.Fuzzy.Builders;

namespace McdaToolkit.Fuzzy.Pipeline;

/// <summary>
/// Entry point for building a fuzzy MCDA pipeline. Call <see cref="ApplyData"/> to proceed to the data configuration phase.
/// </summary>
public class FuzzyPipelineBuilder<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>Sets the fuzzy decision matrix and criteria.</summary>
    public AppliedFuzzyPipelineBuilder<T> ApplyData(Action<FuzzyMcdaProblemBuilder<T>> configure)
    {
        var builder = new FuzzyMcdaProblemBuilder<T>();
        configure(builder);
        return new AppliedFuzzyPipelineBuilder<T>(builder.Build());
    }
}
