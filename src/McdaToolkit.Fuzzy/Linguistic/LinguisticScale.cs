using System.Numerics;

namespace McdaToolkit.Fuzzy.Linguistic;

/// <summary>
/// Maps linguistic terms (for example "Good" or "Very High") to triangular fuzzy numbers.
/// Terms are matched case-insensitively.
/// </summary>
/// <typeparam name="T">Numeric type of the fuzzy numbers.</typeparam>
public sealed class LinguisticScale<T>
    where T : struct, IFloatingPointIeee754<T>
{
    private readonly Dictionary<string, TriangularFuzzyNumber<T>> _terms;

    /// <summary>Creates a scale from term → fuzzy number pairs.</summary>
    /// <param name="terms">The terms of the scale and their fuzzy numbers.</param>
    /// <exception cref="ArgumentException">Two terms are equal, ignoring case.</exception>
    public LinguisticScale(IEnumerable<KeyValuePair<string, TriangularFuzzyNumber<T>>> terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        _terms = new Dictionary<string, TriangularFuzzyNumber<T>>(terms, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>The terms of the scale and their fuzzy numbers.</summary>
    public IReadOnlyDictionary<string, TriangularFuzzyNumber<T>> Terms => _terms;

    /// <summary>Looks up the fuzzy number of a term.</summary>
    /// <returns><see langword="true"/> when the scale defines <paramref name="term"/>.</returns>
    public bool TryGetValue(string? term, out TriangularFuzzyNumber<T> value)
    {
        if (term is null)
        {
            value = default;
            return false;
        }
        return _terms.TryGetValue(term, out value);
    }
}
