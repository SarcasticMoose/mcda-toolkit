using MathNet.Numerics.LinearAlgebra;
using McdaToolkit.Normalization.Normalizers;

namespace McdaToolkit.Normalization.UnitTests.Normalizers;

public class VectorL2NormalizerTests
{
    private readonly VectorL2Normalizer<double> _sut = new();

    [Fact]
    public void Normalize_DividesByL2Norm()
    {
        // 3-4-5 right triangle: sqrt(9+16) = 5
        var data = Vector<double>.Build.DenseOfArray([3.0, 4.0]);

        var result = _sut.Normalize(data);

        Assert.Equal(0.6, result[0], tolerance: 1e-10);
        Assert.Equal(0.8, result[1], tolerance: 1e-10);
    }

    [Fact]
    public void Normalize_ResultVectorHasUnitLength()
    {
        var data = Vector<double>.Build.DenseOfArray([1.0, 2.0, 3.0, 4.0]);

        var result = _sut.Normalize(data);

        var norm = Math.Sqrt(result.Select(v => v * v).Sum());
        Assert.Equal(1.0, norm, tolerance: 1e-10);
    }

    [Fact]
    public void Normalize_ZeroVector_ReturnsAllZeros()
    {
        var data = Vector<double>.Build.DenseOfArray([0.0, 0.0, 0.0]);

        var result = _sut.Normalize(data);

        Assert.All(result, v => Assert.Equal(0.0, v, tolerance: 1e-10));
    }

    [Theory]
    [InlineData(1e30f)]  // squares overflow float (1e60 > 3.4e38)
    [InlineData(1e-25f)] // squares underflow float (1e-50 < 1.4e-45)
    public void Normalize_ExtremeMagnitudesInFloat_GivesSameResultAsUnscaled(float scale)
    {
        var sut = new VectorL2Normalizer<float>();
        var data = Vector<float>.Build.DenseOfArray([3f * scale, 4f * scale]);

        var result = sut.Normalize(data);

        Assert.Equal(0.6f, result[0], tolerance: 1e-6f);
        Assert.Equal(0.8f, result[1], tolerance: 1e-6f);
    }

    [Fact]
    public void Normalize_NormLargerThanMaxValue_DoesNotOverflow()
    {
        // Each element is representable, but the norm itself (≈ 1.41 · MaxValue) is not.
        var data = Vector<double>.Build.DenseOfArray([double.MaxValue, double.MaxValue]);

        var result = _sut.Normalize(data);

        Assert.All(result, v => Assert.Equal(1 / Math.Sqrt(2), v, tolerance: 1e-12));
    }

    [Fact]
    public void Normalize_PreservesSign()
    {
        var data = Vector<double>.Build.DenseOfArray([-3.0, 4.0]);

        var result = _sut.Normalize(data);

        Assert.Equal(-0.6, result[0], tolerance: 1e-10);
        Assert.Equal(0.8, result[1], tolerance: 1e-10);
    }
}
