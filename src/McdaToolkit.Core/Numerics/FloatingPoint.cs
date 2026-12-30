using System.Numerics;

namespace McdaToolkit.Core.Numerics;

/// <summary>
/// Tolerant floating-point comparisons and accurate elementary functions shared by the MCDA method implementations.
/// </summary>
internal static class FloatingPoint<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>
    /// Relative tolerance used for comparisons: 128 units in the last place at 1.0
    /// (≈ 2.8e-14 for <see cref="double"/>, ≈ 1.5e-5 for <see cref="float"/>).
    /// </summary>
    internal static readonly T Tolerance = T.CreateChecked(128) * (T.BitIncrement(T.One) - T.One);

    /// <summary>
    /// <paramref name="difference"/> is zero or indistinguishable from rounding noise
    /// relative to <paramref name="magnitude"/>. Purely relative, so it does not depend on the scale of the data.
    /// </summary>
    internal static bool IsNegligible(T difference, T magnitude)
        => T.Abs(difference) <= Tolerance * magnitude;

    /// <summary>
    /// <paramref name="a"/> &gt; <paramref name="b"/> by more than the tolerance, relative to the larger operand.
    /// +∞ is greater than every finite value (the relative tolerance would be ∞ there).
    /// </summary>
    internal static bool IsGreater(T a, T b)
    {
        var difference = a - b;
        return T.IsPositiveInfinity(difference)
            || difference > Tolerance * T.Max(T.Abs(a), T.Abs(b));
    }

    /// <summary>
    /// eˣ − 1, accurate also for |x| close to 0.
    /// </summary>
    /// <remarks>
    /// <c>T.ExpM1</c> is not used: in .NET it is evaluated as <c>Exp(x) − 1</c>, which loses all significant digits
    /// for small |x|. This uses Kahan's correction (u − 1) · x / ln u with u = eˣ, which cancels the rounding error of u.
    /// </remarks>
    internal static T ExpM1(T x)
    {
        var u = T.Exp(x);
        if (u == T.One)
        {
            return x;
        }

        var uMinusOne = u - T.One;
        if (uMinusOne == -T.One || T.IsPositiveInfinity(u))
        {
            return uMinusOne;
        }

        return uMinusOne * x / T.Log(u);
    }

    /// <summary>
    /// <paramref name="a"/> &lt; <paramref name="b"/> by more than the tolerance
    /// (relative to the magnitude of the operands, but at least absolute).
    /// Intended for values of order one, such as VIKOR Q values or PROMETHEE outranking flows.
    /// </summary>
    internal static bool IsLess(T a, T b)
        => b - a > Tolerance * T.Max(T.One, T.Max(T.Abs(a), T.Abs(b)));
}
