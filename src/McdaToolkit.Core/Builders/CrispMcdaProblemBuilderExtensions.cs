using System.Numerics;
using MathNet.Numerics.LinearAlgebra;

namespace McdaToolkit.Core.Builders;

/// <summary>
/// Provides extension methods for <see cref="CrispMcdaProblemBuilder{T}"/>.
/// </summary>
public static class CrispMcdaProblemBuilderExtensions
{
    /// <summary>Sets the decision matrix from a row-major sequence.</summary>
    public static CrispMcdaProblemBuilder<T> WithMatrix<T>(
        this CrispMcdaProblemBuilder<T> builder,
        IEnumerable<IEnumerable<T>> rows)
        where T : struct, IFloatingPointIeee754<T>
    {
        builder.WithMatrix(Matrix<T>.Build.DenseOfRows(rows));
        return builder;
    }

    /// <summary>Sets the decision matrix.</summary>
    public static CrispMcdaProblemBuilder<T> WithMatrix<T>(
        this CrispMcdaProblemBuilder<T> builder,
        Matrix<T> matrix)
        where T : struct, IFloatingPointIeee754<T>
    {
        builder.WithMatrix(matrix.ToArray());
        return builder;
    }
}
