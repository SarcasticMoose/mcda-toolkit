using System.Numerics;

namespace McdaToolkit.Fuzzy.Linguistic;

/// <summary>
/// Predefined linguistic scales from C.-T. Chen, "Extensions of the TOPSIS for group decision-making under fuzzy
/// environment", Fuzzy Sets and Systems 114 (2000) 1–9.
/// </summary>
/// <typeparam name="T">Numeric type of the fuzzy numbers.</typeparam>
public static class LinguisticScales<T>
    where T : struct, IFloatingPointIeee754<T>
{
    /// <summary>
    /// Seven-level scale for rating alternatives, on [0, 10]:
    /// Very Poor (0, 0, 1), Poor (0, 1, 3), Medium Poor (1, 3, 5), Fair (3, 5, 7),
    /// Medium Good (5, 7, 9), Good (7, 9, 10), Very Good (9, 10, 10).
    /// </summary>
    public static LinguisticScale<T> SevenLevelRating { get; } = Create(
        ("Very Poor", 0, 0, 1),
        ("Poor", 0, 1, 3),
        ("Medium Poor", 1, 3, 5),
        ("Fair", 3, 5, 7),
        ("Medium Good", 5, 7, 9),
        ("Good", 7, 9, 10),
        ("Very Good", 9, 10, 10));

    /// <summary>
    /// Seven-level scale for criterion weights, on [0, 1]:
    /// Very Low (0, 0, 0.1), Low (0, 0.1, 0.3), Medium Low (0.1, 0.3, 0.5), Medium (0.3, 0.5, 0.7),
    /// Medium High (0.5, 0.7, 0.9), High (0.7, 0.9, 1), Very High (0.9, 1, 1).
    /// </summary>
    public static LinguisticScale<T> SevenLevelWeight { get; } = Create(
        ("Very Low", 0, 0, 0.1),
        ("Low", 0, 0.1, 0.3),
        ("Medium Low", 0.1, 0.3, 0.5),
        ("Medium", 0.3, 0.5, 0.7),
        ("Medium High", 0.5, 0.7, 0.9),
        ("High", 0.7, 0.9, 1),
        ("Very High", 0.9, 1, 1));

    private static LinguisticScale<T> Create(params (string Term, double L, double M, double U)[] terms)
        => new(terms.Select(t => KeyValuePair.Create(
            t.Term,
            new TriangularFuzzyNumber<T>(T.CreateChecked(t.L), T.CreateChecked(t.M), T.CreateChecked(t.U)))));
}
