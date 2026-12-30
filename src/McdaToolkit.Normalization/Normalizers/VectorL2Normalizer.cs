using System.Numerics;
using McdaToolkit.Normalization.Abstractions;

namespace McdaToolkit.Normalization.Normalizers;

internal class VectorL2Normalizer<T> : IVectorNormalizer<T>
    where T : struct, IFloatingPointIeee754<T>
{
    public NormalizationMethod Implements => NormalizationMethod.Vector;

    /// <summary>
    /// Divides every element by the Euclidean (L2) norm of the vector.
    /// </summary>
    /// <remarks>
    /// The norm is computed with a scaled sum of squares (as in BLAS <c>nrm2</c>): elements are first divided
    /// by the largest absolute value, so squaring can neither overflow nor underflow. The result is
    /// <c>(xᵢ / max|x|) / √(Σ (xⱼ / max|x|)²)</c>, which never forms the (possibly unrepresentable) norm itself.
    /// </remarks>
    public MathNet.Numerics.LinearAlgebra.Vector<T> Normalize(MathNet.Numerics.LinearAlgebra.Vector<T> data)
    {
        var scale = T.Zero;
        for (int i = 0; i < data.Count; i++)
        {
            scale = T.Max(scale, T.Abs(data[i]));
        }

        if (T.IsZero(scale))
        {
            return data.Map(_ => T.Zero);
        }

        var sumOfSquares = T.Zero;
        for (int i = 0; i < data.Count; i++)
        {
            var ratio = data[i] / scale;
            sumOfSquares += ratio * ratio;
        }

        var scaledNorm = T.Sqrt(sumOfSquares);
        return data.Map(x => x / scale / scaledNorm);
    }
}
