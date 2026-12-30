using System.Numerics;
using McdaToolkit.Fuzzy.Builders;
using McdaToolkit.Pipeline;

namespace McdaToolkit.Fuzzy.Pipeline;

/// <summary>Extension methods that start a fuzzy problem in the MCDA pipeline.</summary>
public static class FuzzyPipelineBuilderExtensions
{
    /// <summary>
    /// Sets the fuzzy decision matrix and criteria, transitioning to the processing configuration phase.
    /// The fuzzy problem then runs in the same pipeline as a crisp one.
    /// </summary>
    public static AppliedFuzzyPipelineBuilder<T> ApplyFuzzyData<T>(
        this PipelineBuilder<T> builder,
        Action<FuzzyMcdaProblemBuilder<T>> configure)
        where T : struct, IFloatingPointIeee754<T>
    {
        ArgumentNullException.ThrowIfNull(builder);
        var problemBuilder = new FuzzyMcdaProblemBuilder<T>();
        configure(problemBuilder);
        return new AppliedFuzzyPipelineBuilder<T>(problemBuilder.Build());
    }
}
