using System.Numerics;

namespace McdaToolkit.Extensions.Algorithms.Promethee.Preference;

/// <summary>
/// Selects the preference function (generalized criterion) applied to pairwise differences on a criterion.
/// </summary>
/// <remarks>
/// Thresholds are expressed in the units of the matrix the method receives, i.e. after the normalization step.
/// If several functions are selected, the last one wins. If none is selected, <see cref="Usual"/> is used.
/// Thresholds are validated as soon as the configuring action has run; invalid values throw <see cref="ArgumentOutOfRangeException"/>.
/// </remarks>
/// <typeparam name="T">The type of the threshold values.</typeparam>
public sealed class PreferenceFunctionBuilder<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private Func<PreferenceFunction<T>> _factory = static () => new UsualPreferenceFunction<T>();

    internal PreferenceFunctionBuilder() { }

    /// <summary>
    /// Usual criterion: strict preference (1) for any positive difference. No thresholds.
    /// </summary>
    public PreferenceFunctionBuilder<T> Usual()
    {
        _factory = static () => new UsualPreferenceFunction<T>();
        return this;
    }

    /// <summary>
    /// U-shape (quasi-criterion): indifference (0) up to <paramref name="indifferenceThreshold"/>, strict preference (1) above it.
    /// </summary>
    /// <param name="indifferenceThreshold">Indifference threshold q ≥ 0.</param>
    public PreferenceFunctionBuilder<T> UShape(T indifferenceThreshold)
    {
        _factory = () => new UShapePreferenceFunction<T>(indifferenceThreshold);
        return this;
    }

    /// <summary>
    /// V-shape (linear preference): preference grows linearly from 0 to 1 as the difference goes from 0 to <paramref name="preferenceThreshold"/>.
    /// </summary>
    /// <param name="preferenceThreshold">Preference threshold p &gt; 0.</param>
    public PreferenceFunctionBuilder<T> VShape(T preferenceThreshold)
    {
        _factory = () => new VShapePreferenceFunction<T>(preferenceThreshold);
        return this;
    }

    /// <summary>
    /// Level criterion: 0 up to q, 1/2 between q and p, 1 above p.
    /// </summary>
    /// <param name="indifferenceThreshold">Indifference threshold q ≥ 0.</param>
    /// <param name="preferenceThreshold">Preference threshold p &gt; q.</param>
    public PreferenceFunctionBuilder<T> Level(T indifferenceThreshold, T preferenceThreshold)
    {
        _factory = () => new LevelPreferenceFunction<T>(indifferenceThreshold, preferenceThreshold);
        return this;
    }

    /// <summary>
    /// Linear criterion with indifference area: 0 up to q, linear growth between q and p, 1 above p.
    /// </summary>
    /// <param name="indifferenceThreshold">Indifference threshold q ≥ 0.</param>
    /// <param name="preferenceThreshold">Preference threshold p &gt; q.</param>
    public PreferenceFunctionBuilder<T> Linear(T indifferenceThreshold, T preferenceThreshold)
    {
        _factory = () => new LinearPreferenceFunction<T>(indifferenceThreshold, preferenceThreshold);
        return this;
    }

    /// <summary>
    /// Gaussian criterion: P(d) = 1 − exp(−d² / (2s²)).
    /// </summary>
    /// <param name="inflectionPoint">Inflection point s &gt; 0, typically between q and p.</param>
    public PreferenceFunctionBuilder<T> Gaussian(T inflectionPoint)
    {
        _factory = () => new GaussianPreferenceFunction<T>(inflectionPoint);
        return this;
    }

    internal PreferenceFunction<T> Build() => _factory();
}
