using McdaToolkit.Fuzzy.Linguistic;

namespace McdaToolkit.Fuzzy.UnitTests;

public class LinguisticScaleTests
{
    private static readonly LinguisticScale<double> Scale = new(new Dictionary<string, TriangularFuzzyNumber<double>>
    {
        ["Low"] = new(0, 0, 0.5),
        ["High"] = new(0.5, 1, 1),
    });

    [Theory]
    [InlineData("High")]
    [InlineData("high")]
    [InlineData("HIGH")]
    public void TryGetValue_MatchesTermIgnoringCase(string term)
    {
        Assert.True(Scale.TryGetValue(term, out var value));
        Assert.Equal(new TriangularFuzzyNumber<double>(0.5, 1, 1), value);
    }

    [Theory]
    [InlineData("Medium")]
    [InlineData(null)]
    public void TryGetValue_ReturnsFalse_ForUndefinedTerm(string? term)
    {
        Assert.False(Scale.TryGetValue(term, out _));
    }

    [Fact]
    public void Constructor_Throws_WhenTermsDifferOnlyInCase()
    {
        Assert.Throws<ArgumentException>(() => new LinguisticScale<double>(
        [
            KeyValuePair.Create("Low", new TriangularFuzzyNumber<double>(0, 0, 1)),
            KeyValuePair.Create("LOW", new TriangularFuzzyNumber<double>(0, 1, 2)),
        ]));
    }

    [Fact]
    public void Terms_ListsAllTerms()
    {
        Assert.Equal(["Low", "High"], Scale.Terms.Keys);
    }

    [Fact]
    public void SevenLevelRating_DefinesChenScale()
    {
        var scale = LinguisticScales<double>.SevenLevelRating;
        Assert.Equal(7, scale.Terms.Count);
        Assert.Equal(new TriangularFuzzyNumber<double>(0, 0, 1), scale.Terms["Very Poor"]);
        Assert.Equal(new TriangularFuzzyNumber<double>(3, 5, 7), scale.Terms["Fair"]);
        Assert.Equal(new TriangularFuzzyNumber<double>(9, 10, 10), scale.Terms["Very Good"]);
        Assert.All(scale.Terms.Values, x => Assert.True(x.IsValid));
    }

    [Fact]
    public void SevenLevelWeight_DefinesChenScale()
    {
        var scale = LinguisticScales<float>.SevenLevelWeight;
        Assert.Equal(7, scale.Terms.Count);
        Assert.Equal(new TriangularFuzzyNumber<float>(0, 0, 0.1f), scale.Terms["Very Low"]);
        Assert.Equal(new TriangularFuzzyNumber<float>(0.3f, 0.5f, 0.7f), scale.Terms["Medium"]);
        Assert.Equal(new TriangularFuzzyNumber<float>(0.9f, 1, 1), scale.Terms["Very High"]);
        Assert.All(scale.Terms.Values, x => Assert.True(x.IsValid && x.Lower >= 0 && x.Upper <= 1));
    }
}
