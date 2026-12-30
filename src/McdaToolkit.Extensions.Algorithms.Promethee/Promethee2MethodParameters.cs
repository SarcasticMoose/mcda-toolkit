using System.Numerics;
using McdaToolkit.Extensions.Algorithms.Promethee.Preference;

namespace McdaToolkit.Extensions.Algorithms.Promethee;

/// <summary>
/// Preference functions used by <see cref="Promethee2Method{T}"/>: one default and optional per-criterion overrides.
/// </summary>
internal sealed record Promethee2MethodParameters<T>
    where T : struct, IFloatingPointIeee754<T>
{
    internal static Promethee2MethodParameters<T> Default => new(new UsualPreferenceFunction<T>(), new Dictionary<int, PreferenceFunction<T>>());

    internal Promethee2MethodParameters(
        PreferenceFunction<T> defaultPreferenceFunction,
        IReadOnlyDictionary<int, PreferenceFunction<T>> criterionPreferenceFunctions)
    {
        DefaultPreferenceFunction = defaultPreferenceFunction;
        CriterionPreferenceFunctions = criterionPreferenceFunctions;
    }

    /// <summary>Preference function for criteria without an override.</summary>
    internal PreferenceFunction<T> DefaultPreferenceFunction { get; }

    /// <summary>Overrides keyed by 0-based criterion index.</summary>
    internal IReadOnlyDictionary<int, PreferenceFunction<T>> CriterionPreferenceFunctions { get; }

    /// <summary>
    /// Resolves the preference function of every criterion.
    /// </summary>
    /// <exception cref="ArgumentException">An override refers to a criterion that does not exist.</exception>
    internal PreferenceFunction<T>[] Resolve(int criteriaCount)
    {
        foreach (var index in CriterionPreferenceFunctions.Keys)
        {
            if (index >= criteriaCount)
            {
                throw new ArgumentException(
                    $"A preference function is configured for criterion index {index}, but the problem has only {criteriaCount} criteria (valid indices: 0 to {criteriaCount - 1}).");
            }
        }

        return [.. Enumerable.Range(0, criteriaCount)
            .Select(i => CriterionPreferenceFunctions.GetValueOrDefault(i, DefaultPreferenceFunction))];
    }
}
