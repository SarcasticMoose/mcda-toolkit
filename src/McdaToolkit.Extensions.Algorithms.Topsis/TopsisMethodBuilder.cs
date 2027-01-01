using System.Diagnostics.CodeAnalysis;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Extensions.Algorithms.Topsis.Result;

namespace McdaToolkit.Extensions.Algorithms.Topsis;

/// <summary>
/// Builder for creating <see cref="TopsisMethod{T}"/> instances.
/// </summary>
/// <typeparam name="T">The type of the result values.</typeparam>
[ExcludeFromCodeCoverage]
public sealed class TopsisMethodBuilder<T>
    where T : struct, System.Numerics.IFloatingPointIeee754<T>
{
    /// <summary>
    /// Builds the TOPSIS method instance.
    /// </summary>
    /// <returns>The TOPSIS method instance.</returns>
    public ICrispMcdaMethod<T, TopsisMethodResult<T>> Build()
    {
        return new TopsisMethod<T>();
    }
}
