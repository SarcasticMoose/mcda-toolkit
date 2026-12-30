# McdaToolkit.Core

Core library of [MCDA Toolkit](https://github.com/SarcasticMoose/mcda-toolkit). Holds the domain model shared by the
pipeline and the methods: decision problems, criteria, the method and result contracts, and numerical helpers.
It is not published on its own; the `McdaToolkit` package ships it.

---

## Decision problems

A decision problem is a matrix (rows are alternatives, columns are criteria) paired with one criterion definition per
column. Every kind of problem implements the marker `IMcdaProblem<T>`, so the pipeline can run any of them:

| Kind | Problem | Criterion | Builders |
|---|---|---|---|
| Crisp | `CrispMcdaProblem<T>` | `CrispCriterionDefinition<T>` | `CrispMcdaProblemBuilder<T>`, `CrispCriterionBuilder<T>` |
| Fuzzy | `FuzzyMcdaProblem<T>` | `FuzzyCriterionDefinition<T>` | `FuzzyMcdaProblemBuilder<T>`, `FuzzyCriterionBuilder<T>` |

The fuzzy types live in `McdaToolkit.Fuzzy`. `CriterionType` (benefit or cost) is shared by both.

Problems are not created directly: the builders are handed to you by the pipeline, which validates the result.

```csharp
var built = new PipelineBuilder<double>()
    .ApplyCrispData(problem => problem
        .WithMatrix(new[,]
        {
            { 8.0, 7.0 },
            { 5.0, 9.0 },
            { 6.0, 6.0 },
        })
        .AddCriterion(c => c.WithName("Cost").WithType(CriterionType.Cost).WithWeight(0.4))
        .AddCriterion(c => c.WithName("Quality").WithType(CriterionType.Benefit).WithWeight(0.6)))
    .ApplyNormalizationStep(n => n.WithMethod(NormalizationMethod.MinMax))
    .Build();

if (!built.IsSuccess(out var executor))
    return;

var result = executor.Execute(new TopsisMethodBuilder<double>().Build());
```

## Methods

A method implements `IMcdaMethod<TProblem, T, TResult>` and only accepts the kind of problem it was written for:

| Contract | Problem |
|---|---|
| `IMcdaMethod<TProblem, T, TResult>` | any `IMcdaProblem<T>` |
| `ICrispMcdaMethod<T, TResult>` | `CrispMcdaProblem<T>` |
| `IFuzzyMcdaMethod<T, TResult>` | `FuzzyMcdaProblem<T>` |

The interfaces are public so methods can be held and passed around, but their `Execute` member is internal: methods
come from the library's method packages, each with its own builder and result type. Every result implements
`IMcdaResult<T>`, and the pipeline wraps it in `McdaSolved<T, TResult>`.

## Numerics

`Numerics` holds internal helpers the method packages share to stay numerically stable: `CompensatedSum<T>`
(Neumaier compensated summation) and `FloatingPoint<T>` (comparisons that treat values equal up to rounding errors as
ties, and accurate elementary functions).
