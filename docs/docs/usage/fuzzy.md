---
sidebar_position: 3
description: Ratings and weights as triangular fuzzy numbers or linguistic terms, validated and run through the pipeline.
---

# Fuzzy numbers

Some decisions do not come with exact numbers. An expert says a supplier is "good", a delivery takes
"about 3 to 5 days", a criterion is "very important". Fuzzy numbers let you put these judgments
into the decision problem as they are, without picking one number for each.

## Installation

Everything on this page lives in the `McdaToolkit.Fuzzy` package. You don't install it yourself:
it works like `McdaToolkit`, and every fuzzy method package depends on it, so installing the method
brings it in together with `McdaToolkit`. The fuzzy methods are listed on
[Algorithms](../extensions/algorithms/overview.mdx).

## Triangular fuzzy numbers

A triangular fuzzy number (TFN) is written `(l, m, u)`:

- `m` is the most plausible value,
- `l` and `u` are the smallest and largest values that are still possible.

"About 3 to 5 days, most likely 4" is `(3, 4, 5)`. A precise value `x` is the TFN `(x, x, x)`.

```csharp
var delivery = new TriangularFuzzyNumber<double>(3, 4, 5);
var price = TriangularFuzzyNumber<double>.Crisp(1200);
```

A TFN is well-formed when all three values are finite and `l ≤ m ≤ u`. Creating one does not check
this; the pipeline checks the whole problem when you call `Build` and reports every malformed number.

`TriangularFuzzyNumber<T>` also offers the usual arithmetic (`+`, `−`, `*`), the vertex distance
`VertexDistance(a, b)` and two ways to turn a TFN into one number: `Centroid()` gives `(l + m + u) / 3`,
`GradedMean()` gives `(l + 4m + u) / 6`.

## Describing the problem

A fuzzy problem runs in the same [pipeline](./pipeline/problem.mdx) as a crisp one. The only
difference is the first call: `ApplyFuzzyData` instead of `ApplyCrispData`, then `Build` and `Execute` as
usual. The matrix holds TFNs, and each criterion gets a fuzzy weight. `ApplyFuzzyData` comes from the
`McdaToolkit.Fuzzy.Pipeline` namespace.

```csharp
var built = new PipelineBuilder<double>()
    .ApplyFuzzyData(problem => problem
        .WithMatrix(new TriangularFuzzyNumber<double>[,]
        {
            { new(7, 9, 10), new(3, 4, 5) },
            { new(5, 7, 9),  new(2, 3, 4) },
        })
        .AddCriterion(c => c.WithName("Quality").WithType(CriterionType.Benefit)
            .WithWeight(new TriangularFuzzyNumber<double>(0.7, 0.9, 1)))
        .AddCriterion(c => c.WithName("Delivery days").WithType(CriterionType.Cost)
            .WithWeight(0.5)))
    .Build();
```

`WithWeight` takes a TFN, a plain number (stored as `(w, w, w)`) or a linguistic term.

Unlike a crisp problem, a fuzzy one needs no normalization step: a fuzzy method normalizes the
fuzzy matrix itself and applies `CriterionType.Cost` on the way.

## Linguistic terms

Instead of numbers you can use words. A `LinguisticScale<T>` maps each term to a TFN, and both the
matrix and the weights accept terms:

```csharp
var ratings = LinguisticScales<double>.SevenLevelRating;
var weights = LinguisticScales<double>.SevenLevelWeight;

new PipelineBuilder<double>()
    .ApplyFuzzyData(problem => problem
        .WithMatrix(new[,]
        {
            { "Good",        "Very Good" },
            { "Medium Good", "Fair" },
        }, ratings)
        .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight("High", weights))
        .AddCriterion(c => c.WithType(CriterionType.Benefit).WithWeight("Medium", weights)));
```

Terms are matched ignoring case. A term the scale does not define is reported by `Build` as an
`UnknownLinguisticTermError`, together with any other errors.

### Predefined scales

Both scales come from Chen [[1]](#references).

| `SevenLevelRating` | TFN | `SevenLevelWeight` | TFN |
| --- | --- | --- | --- |
| Very Poor | (0, 0, 1) | Very Low | (0, 0, 0.1) |
| Poor | (0, 1, 3) | Low | (0, 0.1, 0.3) |
| Medium Poor | (1, 3, 5) | Medium Low | (0.1, 0.3, 0.5) |
| Fair | (3, 5, 7) | Medium | (0.3, 0.5, 0.7) |
| Medium Good | (5, 7, 9) | Medium High | (0.5, 0.7, 0.9) |
| Good | (7, 9, 10) | High | (0.7, 0.9, 1) |
| Very Good | (9, 10, 10) | Very High | (0.9, 1, 1) |

### Your own scale

```csharp
var risk = new LinguisticScale<double>(new Dictionary<string, TriangularFuzzyNumber<double>>
{
    ["Low"]    = new(1, 1, 3),
    ["Medium"] = new(2, 4, 6),
    ["High"]   = new(5, 7, 7),
});
```

## Validation

`Build` returns a failed `Result` listing every problem it finds. Row, column and criterion numbers in
the messages start at 1.

| Error | When |
| --- | --- |
| `NullMatrixDataError` | `WithMatrix` was never called |
| `EmptyFuzzyMatrixError` | the matrix has no rows or no columns |
| `MatrixColumnLengthNotEqualWeightsVectorLengthError` | the number of columns differs from the number of criteria |
| `UnknownLinguisticTermError` | a term is not defined in its scale |
| `InvalidFuzzyRatingError` | a rating is not finite, is negative, or breaks `l ≤ m ≤ u` |
| `InvalidFuzzyWeightError` | a weight is not finite, breaks `l ≤ m ≤ u`, or lies outside [0, 1] |
| `UndefinedCriterionTypeError` | `WithType` was not called for a criterion |
| `NonPositiveCostRatingError` | a rating of a cost criterion has `l = 0` |
| `ZeroBenefitColumnError` | every rating of a benefit criterion is `(0, 0, 0)` |

Weights do not have to sum to 1: fuzzy weights express the importance of each criterion on its own,
on the [0, 1] scale.

The last two rules come from the fuzzy normalization: a cost rating is divided by its values, and a
benefit column by its largest upper value.

## Running a method

```csharp
if (!built.IsSuccess(out var executor)) return;

var method = new FuzzyTopsisMethodBuilder<double>().Build();
var ranking = executor.Execute(method);
```

As for a crisp problem, the result is a `Result<McdaSolved<T, TResult>>` with the method's result
in `Solution`. The page of each method explains its result.

The executor knows which kind of problem it holds, so a method for crisp problems can't be passed to
a fuzzy executor, nor the other way round: the code doesn't compile.

## Comparing with a crisp method

To see whether the uncertainty changes the decision, rank the same data with a crisp method too.
`Defuzzify` turns the fuzzy problem of an executor into a crisp one and returns the crisp pipeline
stage, so you add normalization and build it as usual:

```csharp
using McdaToolkit.Fuzzy.Defuzzification;

var fuzzyRanking = executor.Execute(new FuzzyTopsisMethodBuilder<double>().Build());

var crispBuilt = executor
    .Defuzzify(DefuzzificationMethod.Centroid)
    .ApplyNormalizationStep(n => n.WithMethod(NormalizationMethod.Vector))
    .Build();

if (crispBuilt.IsSuccess(out var crisp))
{
    var crispRanking = crisp.Execute(new TopsisMethodBuilder<double>().Build());
}
```

Each rating and weight becomes one number:

| `DefuzzificationMethod` | Value of `(l, m, u)` |
| --- | --- |
| `Centroid` | `(l + m + u) / 3` |
| `GradedMean` | `(l + 4m + u) / 6` |

Crisp weights must add up to 1 and fuzzy weights don't, so the defuzzified weights are divided by
their sum. Their ratios stay the same. `Build` then runs the crisp checks listed in
[Build and execute](./pipeline/build-and-execute.mdx#build); if every weight defuzzifies to 0, it
reports `WeightNotSumToOneError`.

Defuzzification drops the spread between `l` and `u`, so the two rankings can differ. The choice of
`DefuzzificationMethod` affects the crisp ranking too. A crisp method also normalizes differently
from a fuzzy one, so part of any difference comes from the methods themselves.

## References

1. Chen, C.-T. (2000). Extensions of the TOPSIS for group decision-making under fuzzy environment.
   *Fuzzy Sets and Systems, 114*(1), 1–9. https://doi.org/10.1016/S0165-0114(97)00377-1
