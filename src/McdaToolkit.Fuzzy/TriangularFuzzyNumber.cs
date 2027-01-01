using System.Numerics;

namespace McdaToolkit.Fuzzy;

/// <summary>
/// Triangular fuzzy number (TFN) Ã = (l, m, u): the membership function rises linearly from 0 at
/// <see cref="Lower"/> to 1 at <see cref="Middle"/> and falls linearly back to 0 at <see cref="Upper"/>.
/// </summary>
/// <remarks>
/// A TFN is well-formed when all three values are finite and l ≤ m ≤ u (see <see cref="IsValid"/>).
/// Construction does not check this: the pipeline validates the whole problem and reports every malformed number
/// as a validation error.
/// </remarks>
/// <typeparam name="T">Numeric type of the three defining values.</typeparam>
/// <param name="Lower">Smallest possible value (l); membership is 0 here.</param>
/// <param name="Middle">Most plausible value (m); membership is 1 here.</param>
/// <param name="Upper">Largest possible value (u); membership is 0 here.</param>
public readonly record struct TriangularFuzzyNumber<T>(T Lower, T Middle, T Upper)
    where T : struct, IFloatingPointIeee754<T>
{
    private static readonly T Three = T.CreateChecked(3);
    private static readonly T Four = T.CreateChecked(4);
    private static readonly T Six = T.CreateChecked(6);

    /// <summary>Creates the crisp number (x, x, x), a TFN without uncertainty.</summary>
    public static TriangularFuzzyNumber<T> Crisp(T value) => new(value, value, value);

    /// <summary>
    /// <see langword="true"/> when all three values are finite and <see cref="Lower"/> ≤ <see cref="Middle"/> ≤ <see cref="Upper"/>.
    /// </summary>
    public bool IsValid =>
        T.IsFinite(Lower) && T.IsFinite(Middle) && T.IsFinite(Upper)
        && Lower <= Middle && Middle <= Upper;

    /// <summary>Fuzzy addition: (l₁ + l₂, m₁ + m₂, u₁ + u₂).</summary>
    public static TriangularFuzzyNumber<T> operator +(TriangularFuzzyNumber<T> a, TriangularFuzzyNumber<T> b)
        => new(a.Lower + b.Lower, a.Middle + b.Middle, a.Upper + b.Upper);

    /// <summary>Fuzzy subtraction: (l₁ − u₂, m₁ − m₂, u₁ − l₂).</summary>
    public static TriangularFuzzyNumber<T> operator -(TriangularFuzzyNumber<T> a, TriangularFuzzyNumber<T> b)
        => new(a.Lower - b.Upper, a.Middle - b.Middle, a.Upper - b.Lower);

    /// <summary>
    /// Approximate fuzzy multiplication: (l₁·l₂, m₁·m₂, u₁·u₂).
    /// The product of two TFNs is not triangular; this is the standard approximation,
    /// valid for non-negative numbers.
    /// </summary>
    public static TriangularFuzzyNumber<T> operator *(TriangularFuzzyNumber<T> a, TriangularFuzzyNumber<T> b)
        => new(a.Lower * b.Lower, a.Middle * b.Middle, a.Upper * b.Upper);

    /// <summary>Scales by a real number. A negative factor swaps the lower and upper value.</summary>
    public static TriangularFuzzyNumber<T> operator *(TriangularFuzzyNumber<T> a, T factor)
        => T.IsNegative(factor)
            ? new(a.Upper * factor, a.Middle * factor, a.Lower * factor)
            : new(a.Lower * factor, a.Middle * factor, a.Upper * factor);

    /// <inheritdoc cref="op_Multiply(TriangularFuzzyNumber{T}, T)"/>
    public static TriangularFuzzyNumber<T> operator *(T factor, TriangularFuzzyNumber<T> a) => a * factor;

    /// <summary>Defuzzifies by the centroid: (l + m + u) / 3.</summary>
    public T Centroid() => (Lower + Middle + Upper) / Three;

    /// <summary>Defuzzifies by the graded mean integration: (l + 4m + u) / 6.</summary>
    public T GradedMean() => (Lower + Four * Middle + Upper) / Six;

    /// <summary>
    /// Vertex distance d(Ã, B̃) = √(⅓ [(l₁ − l₂)² + (m₁ − m₂)² + (u₁ − u₂)²]).
    /// </summary>
    /// <remarks>
    /// The differences are divided by the largest absolute difference before squaring and the result is rescaled,
    /// so squaring can neither overflow nor underflow, whatever the magnitude of the values.
    /// </remarks>
    public static T VertexDistance(TriangularFuzzyNumber<T> a, TriangularFuzzyNumber<T> b)
    {
        var dl = a.Lower - b.Lower;
        var dm = a.Middle - b.Middle;
        var du = a.Upper - b.Upper;

        var scale = T.Max(T.Abs(dl), T.Max(T.Abs(dm), T.Abs(du)));
        if (T.IsZero(scale))
        {
            return T.Zero;
        }

        dl /= scale;
        dm /= scale;
        du /= scale;
        return scale * T.Sqrt((dl * dl + dm * dm + du * du) / Three);
    }
}
