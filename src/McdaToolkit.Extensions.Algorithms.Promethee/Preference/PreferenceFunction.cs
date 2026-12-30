using System.Numerics;
using McdaToolkit.Core.Numerics;

namespace McdaToolkit.Extensions.Algorithms.Promethee.Preference;

/// <summary>
/// Generalized criterion of PROMETHEE: maps the difference d = gⱼ(a) − gⱼ(b) between two alternatives
/// on one criterion to the preference degree Pⱼ(a, b) ∈ [0, 1].
/// </summary>
/// <remarks>
/// The method calls <see cref="Evaluate"/> only for differences that are positive and not within rounding noise
/// (d ≤ 0 always gives 0). The difference may be +∞ when subtracting the evaluations overflows;
/// every implementation returns 1 for it, never NaN.
/// </remarks>
internal abstract record PreferenceFunction<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>
    /// Computes the preference degree for a positive difference <paramref name="d"/>.
    /// </summary>
    internal abstract T Evaluate(T d);

    /// <summary>
    /// Clamps a value computed from a continuous formula to [0, 1] (guards against rounding slightly outside the range).
    /// </summary>
    private protected static T ClampToUnit(T value) => T.Clamp(value, T.Zero, T.One);

    private protected static void EnsureThreshold(T value, string name, bool allowZero)
    {
        if (!T.IsFinite(value) || value < T.Zero || (!allowZero && T.IsZero(value)))
        {
            throw new ArgumentOutOfRangeException(
                name,
                value,
                allowZero
                    ? "Threshold must be a finite, non-negative number."
                    : "Threshold must be a finite, positive number.");
        }
    }

    private protected static void EnsureOrdered(T indifference, T preference)
    {
        if (!(indifference < preference))
        {
            throw new ArgumentOutOfRangeException(
                "indifferenceThreshold",
                indifference,
                $"Indifference threshold must be lower than the preference threshold ({preference}).");
        }
    }
}

/// <summary>
/// Usual criterion (type I): P(d) = 1 for every d &gt; 0. No thresholds.
/// </summary>
internal sealed record UsualPreferenceFunction<T> : PreferenceFunction<T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal override T Evaluate(T d) => T.One;
}

/// <summary>
/// U-shape (quasi-criterion, type II): P(d) = 0 for d ≤ q, 1 for d &gt; q.
/// </summary>
internal sealed record UShapePreferenceFunction<T> : PreferenceFunction<T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal UShapePreferenceFunction(T indifferenceThreshold)
    {
        EnsureThreshold(indifferenceThreshold, nameof(indifferenceThreshold), allowZero: true);
        Q = indifferenceThreshold;
    }

    /// <summary>Indifference threshold q.</summary>
    internal T Q { get; }

    internal override T Evaluate(T d) => FloatingPoint<T>.IsGreater(d, Q) ? T.One : T.Zero;
}

/// <summary>
/// V-shape (criterion with linear preference, type III): P(d) = d / p for d ≤ p, 1 for d &gt; p.
/// </summary>
internal sealed record VShapePreferenceFunction<T> : PreferenceFunction<T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal VShapePreferenceFunction(T preferenceThreshold)
    {
        EnsureThreshold(preferenceThreshold, nameof(preferenceThreshold), allowZero: false);
        P = preferenceThreshold;
    }

    /// <summary>Preference threshold p.</summary>
    internal T P { get; }

    internal override T Evaluate(T d) => ClampToUnit(d / P);
}

/// <summary>
/// Level criterion (type IV): P(d) = 0 for d ≤ q, 1/2 for q &lt; d ≤ p, 1 for d &gt; p.
/// </summary>
internal sealed record LevelPreferenceFunction<T> : PreferenceFunction<T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal LevelPreferenceFunction(T indifferenceThreshold, T preferenceThreshold)
    {
        EnsureThreshold(indifferenceThreshold, nameof(indifferenceThreshold), allowZero: true);
        EnsureThreshold(preferenceThreshold, nameof(preferenceThreshold), allowZero: false);
        EnsureOrdered(indifferenceThreshold, preferenceThreshold);
        Q = indifferenceThreshold;
        P = preferenceThreshold;
    }

    /// <summary>Indifference threshold q.</summary>
    internal T Q { get; }

    /// <summary>Preference threshold p.</summary>
    internal T P { get; }

    internal override T Evaluate(T d)
    {
        if (!FloatingPoint<T>.IsGreater(d, Q))
        {
            return T.Zero;
        }
        return FloatingPoint<T>.IsGreater(d, P) ? T.One : T.One / (T.One + T.One);
    }
}

/// <summary>
/// Linear criterion with indifference area (type V): P(d) = 0 for d ≤ q, (d − q) / (p − q) for q &lt; d ≤ p, 1 for d &gt; p.
/// </summary>
internal sealed record LinearPreferenceFunction<T> : PreferenceFunction<T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal LinearPreferenceFunction(T indifferenceThreshold, T preferenceThreshold)
    {
        EnsureThreshold(indifferenceThreshold, nameof(indifferenceThreshold), allowZero: true);
        EnsureThreshold(preferenceThreshold, nameof(preferenceThreshold), allowZero: false);
        EnsureOrdered(indifferenceThreshold, preferenceThreshold);
        Q = indifferenceThreshold;
        P = preferenceThreshold;
    }

    /// <summary>Indifference threshold q.</summary>
    internal T Q { get; }

    /// <summary>Preference threshold p.</summary>
    internal T P { get; }

    internal override T Evaluate(T d)
    {
        if (d <= Q)
        {
            return T.Zero;
        }
        // p − q is exact up to one rounding and positive (validated q < p); d = +∞ gives +∞ → 1.
        return d >= P ? T.One : ClampToUnit((d - Q) / (P - Q));
    }
}

/// <summary>
/// Gaussian criterion (type VI): P(d) = 1 − exp(−d² / (2s²)).
/// </summary>
internal sealed record GaussianPreferenceFunction<T> : PreferenceFunction<T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal GaussianPreferenceFunction(T inflectionPoint)
    {
        EnsureThreshold(inflectionPoint, nameof(inflectionPoint), allowZero: false);
        S = inflectionPoint;
    }

    /// <summary>Inflection point s of the curve.</summary>
    internal T S { get; }

    /// <summary>
    /// Computed as −expm1(−(d/s)² / 2): d is divided by s before squaring, so s² cannot underflow to 0
    /// (which would give 0 / 0), and an accurate expm1 avoids the cancellation of 1 − exp(x) for small differences.
    /// </summary>
    internal override T Evaluate(T d)
    {
        var ratio = d / S;
        return ClampToUnit(-FloatingPoint<T>.ExpM1(-(ratio * ratio) / (T.One + T.One)));
    }
}
