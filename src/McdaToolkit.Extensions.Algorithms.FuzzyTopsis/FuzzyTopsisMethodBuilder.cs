using System.Diagnostics.CodeAnalysis;
using McdaToolkit.Extensions.Algorithms.FuzzyTopsis.Result;
using McdaToolkit.Fuzzy.Abstractions;

namespace McdaToolkit.Extensions.Algorithms.FuzzyTopsis;

/// <summary>
/// Builder for creating <see cref="FuzzyTopsisMethod{T}"/> instances.
/// </summary>
/// <typeparam name="T">The type of the result values.</typeparam>
[ExcludeFromCodeCoverage]
public sealed class FuzzyTopsisMethodBuilder<T>
    where T : struct, System.Numerics.IFloatingPointIeee754<T>
{
    /// <summary>
    /// Builds the Fuzzy TOPSIS method instance.
    /// </summary>
    /// <returns>The Fuzzy TOPSIS method instance.</returns>
    public IFuzzyMcdaMethod<T, FuzzyTopsisMethodResult<T>> Build()
    {
        return new FuzzyTopsisMethod<T>();
    }
}
