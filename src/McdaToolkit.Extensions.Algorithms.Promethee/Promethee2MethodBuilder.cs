using System.Diagnostics.CodeAnalysis;
using McdaToolkit.Core.Abstractions;
using McdaToolkit.Extensions.Algorithms.Promethee.Preference;
using McdaToolkit.Extensions.Algorithms.Promethee.Result;

namespace McdaToolkit.Extensions.Algorithms.Promethee;

/// <summary>
/// Builder for creating <see cref="Promethee2Method{T}"/> instances.
/// </summary>
/// <remarks>
/// Without configuration every criterion uses the usual preference function.
/// </remarks>
/// <typeparam name="T">The type of the result values.</typeparam>
[ExcludeFromCodeCoverage]
public sealed class Promethee2MethodBuilder<T>
    where T : struct, System.Numerics.IFloatingPointIeee754<T>
{
    private PreferenceFunction<T> _defaultPreferenceFunction = new UsualPreferenceFunction<T>();
    private readonly Dictionary<int, PreferenceFunction<T>> _criterionPreferenceFunctions = [];

    /// <summary>
    /// Sets the preference function used for every criterion that has no function of its own.
    /// </summary>
    /// <param name="configure">An action selecting the preference function.</param>
    /// <returns>The current builder instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A threshold is invalid.</exception>
    public Promethee2MethodBuilder<T> WithPreferenceFunction(Action<PreferenceFunctionBuilder<T>> configure)
    {
        _defaultPreferenceFunction = BuildPreferenceFunction(configure);
        return this;
    }

    /// <summary>
    /// Sets the preference function for one criterion, overriding the default one.
    /// </summary>
    /// <param name="criterionIndex">0-based index of the criterion, in the order the criteria were added.</param>
    /// <param name="configure">An action selecting the preference function.</param>
    /// <returns>The current builder instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="criterionIndex"/> is negative, or a threshold is invalid.
    /// </exception>
    public Promethee2MethodBuilder<T> WithPreferenceFunction(int criterionIndex, Action<PreferenceFunctionBuilder<T>> configure)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(criterionIndex);
        _criterionPreferenceFunctions[criterionIndex] = BuildPreferenceFunction(configure);
        return this;
    }

    /// <summary>
    /// Builds the PROMETHEE II method instance.
    /// </summary>
    /// <returns>The PROMETHEE II method instance.</returns>
    public ICrispMcdaMethod<T, Promethee2MethodResult<T>> Build()
    {
        return new Promethee2Method<T>(
            new Promethee2MethodParameters<T>(_defaultPreferenceFunction, new Dictionary<int, PreferenceFunction<T>>(_criterionPreferenceFunctions)));
    }

    private static PreferenceFunction<T> BuildPreferenceFunction(Action<PreferenceFunctionBuilder<T>> configure)
    {
        var builder = new PreferenceFunctionBuilder<T>();
        configure(builder);
        return builder.Build();
    }
}
