namespace McdaToolkit.Fuzzy.Defuzzification;

/// <summary>How a triangular fuzzy number (l, m, u) is turned into one crisp number.</summary>
public enum DefuzzificationMethod
{
    /// <summary>The centroid (l + m + u) / 3: the three values weigh equally.</summary>
    Centroid,

    /// <summary>The graded mean integration (l + 4m + u) / 6: the most plausible value weighs most.</summary>
    GradedMean,
}
