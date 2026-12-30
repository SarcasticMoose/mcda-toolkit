using System.Numerics;
using McdaToolkit.Core;

namespace McdaToolkit.Validation.Context;

internal readonly record struct RawCrispInput<T>(
    T[,]? Matrix,
    List<CrispCriterionDefinition<T>>? Criteria
) where T : struct, IFloatingPointIeee754<T>;
