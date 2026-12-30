using McdaToolkit.Extensions.Algorithms.Promethee.Preference;

namespace McdaToolkit.Extensions.Algorithms.Promethee.UnitTests;

public class PreferenceFunctionTests
{
    private static PreferenceFunction<double> Build(Action<PreferenceFunctionBuilder<double>> configure)
    {
        var builder = new PreferenceFunctionBuilder<double>();
        configure(builder);
        return builder.Build();
    }

    [Theory]
    [InlineData(1e-300, 1.0)]
    [InlineData(0.5, 1.0)]
    [InlineData(double.PositiveInfinity, 1.0)]
    public void Usual_ReturnsFullPreference(double d, double expected)
        => Assert.Equal(expected, Build(f => f.Usual()).Evaluate(d));

    [Theory]
    [InlineData(0.1, 0.0)]
    [InlineData(0.2, 0.0)]
    [InlineData(0.20001, 1.0)]
    [InlineData(double.PositiveInfinity, 1.0)]
    public void UShape_ReturnsExpectedPreference(double d, double expected)
        => Assert.Equal(expected, Build(f => f.UShape(0.2)).Evaluate(d));

    [Theory]
    [InlineData(0.1, 0.25)]
    [InlineData(0.4, 1.0)]
    [InlineData(0.9, 1.0)]
    [InlineData(double.PositiveInfinity, 1.0)]
    public void VShape_ReturnsExpectedPreference(double d, double expected)
        => Assert.Equal(expected, Build(f => f.VShape(0.4)).Evaluate(d), 1e-15);

    [Theory]
    [InlineData(0.1, 0.0)]
    [InlineData(0.2, 0.0)]
    [InlineData(0.3, 0.5)]
    [InlineData(0.4, 0.5)]
    [InlineData(0.5, 1.0)]
    [InlineData(double.PositiveInfinity, 1.0)]
    public void Level_ReturnsExpectedPreference(double d, double expected)
        => Assert.Equal(expected, Build(f => f.Level(0.2, 0.4)).Evaluate(d));

    [Theory]
    [InlineData(0.1, 0.0)]
    [InlineData(0.2, 0.0)]
    [InlineData(0.3, 0.5)]
    [InlineData(0.4, 1.0)]
    [InlineData(double.PositiveInfinity, 1.0)]
    public void Linear_ReturnsExpectedPreference(double d, double expected)
        => Assert.Equal(expected, Build(f => f.Linear(0.2, 0.4)).Evaluate(d), 1e-15);

    [Theory]
    [InlineData(0.5, 0.39346934028736658)]
    [InlineData(1.0, 0.86466471676338730)]
    [InlineData(double.PositiveInfinity, 1.0)]
    public void Gaussian_ReturnsExpectedPreference(double d, double expected)
        => Assert.Equal(expected, Build(f => f.Gaussian(0.5)).Evaluate(d), 1e-15);

    [Fact]
    public void LastSelectedFunction_Wins()
        => Assert.IsType<VShapePreferenceFunction<double>>(Build(f => f.UShape(0.1).VShape(0.2)));

    [Fact]
    public void NoSelection_DefaultsToUsual()
        => Assert.IsType<UsualPreferenceFunction<double>>(Build(_ => { }));

    public static TheoryData<string, double, double> InvalidThresholds() => new()
    {
        { "ushape", -0.1, 0 },
        { "ushape", double.NaN, 0 },
        { "vshape", 0, 0 },
        { "vshape", 0, -1 },
        { "vshape", 0, double.PositiveInfinity },
        { "level", 0.3, 0.3 },
        { "level", 0.4, 0.3 },
        { "level", -0.1, 0.3 },
        { "linear", 0.3, 0.3 },
        { "linear", 0.5, 0.3 },
        { "linear", 0.1, double.NaN },
        { "gaussian", 0, 0 },
        { "gaussian", 0, -0.5 },
    };

    [Theory]
    [MemberData(nameof(InvalidThresholds))]
    public void InvalidThresholds_Throw(string function, double q, double p)
    {
        Action<PreferenceFunctionBuilder<double>> configure = function switch
        {
            "ushape" => f => f.UShape(q),
            "vshape" => f => f.VShape(p),
            "level" => f => f.Level(q, p),
            "linear" => f => f.Linear(q, p),
            _ => f => f.Gaussian(p),
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => Build(configure));
    }

    [Fact]
    public void MethodBuilder_ValidatesThresholdsAndCriterionIndex()
    {
        var builder = new Promethee2MethodBuilder<double>();

        Assert.Throws<ArgumentOutOfRangeException>(() => builder.WithPreferenceFunction(f => f.VShape(-1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => builder.WithPreferenceFunction(-1, f => f.Usual()));
    }
}

public class FloatingPointTests
{
    [Theory]
    [InlineData(-5e-21, -5e-21)]
    [InlineData(1e-10, 1.00000000005e-10)]
    [InlineData(-0.5, -0.39346934028736658)]
    [InlineData(1.0, 1.7182818284590453)]
    [InlineData(-1000.0, -1.0)]
    [InlineData(double.NegativeInfinity, -1.0)]
    public void ExpM1_IsAccurate(double x, double expected)
        => Assert.Equal(expected, FloatingPoint<double>.ExpM1(x), Math.Abs(expected) * 1e-15);

    [Fact]
    public void ExpM1_IsAccurateForFloat()
        => Assert.Equal(-1e-10f, FloatingPoint<float>.ExpM1(-1e-10f), 1e-17f);
}
