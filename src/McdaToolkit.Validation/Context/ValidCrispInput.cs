using System.Numerics;
using McdaToolkit.Core;

namespace McdaToolkit.Validation.Context;

internal readonly record struct ValidCrispInput<T>(
    T[,] Matrix,
    CrispCriterionDefinition<T>[] Criteria
) where T : struct, IFloatingPointIeee754<T>;
