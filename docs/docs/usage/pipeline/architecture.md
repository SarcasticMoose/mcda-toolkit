---
sidebar_position: 4
description: The types behind the pipeline, how steps are chained, and where validation happens.
---

# Architecture

The pipeline is a chain of four types. Each call moves you to the next one, so the steps can only be
written in one order:

| Call | Returns |
| --- | --- |
| `new PipelineBuilder<T>()` | `PipelineBuilder<T>` |
| `.ApplyCrispData(…)` | `AppliedCrispPipelineBuilder<T>` |
| `.Build()` | `Result<CrispPipelineExecutor<T>>` |
| `.Execute(method)` | `Result<McdaSolved<T, TResult>>` |

Steps can only be added after `ApplyCrispData`, because they work on the data, and there is no way to add
a step to a built executor. `Execute` can be called as many times as you like.

## One engine for every kind of problem

The types above are the crisp face of a pipeline that is generic over the problem it runs:

| Generic type | Crisp | Fuzzy |
| --- | --- | --- |
| `IMcdaProblem<T>` | `CrispMcdaProblem<T>` | `FuzzyMcdaProblem<T>` |
| `AppliedPipelineBuilder<TProblem, T>` | `AppliedCrispPipelineBuilder<T>` | `AppliedFuzzyPipelineBuilder<T>` |
| `PipelineExecutor<TProblem, T>` | `CrispPipelineExecutor<T>` | `FuzzyPipelineExecutor<T>` |
| `IPreProcessingStep<TProblem, T>` | `ICrispPreProcessingStep<T>` | |
| `IMcdaMethod<TProblem, T, TResult>` | `ICrispMcdaMethod<T, TResult>` | `IFuzzyMcdaMethod<T, TResult>` |

Steps, validation and execution are implemented once, in the generic types. Both kinds start from
`new PipelineBuilder<T>()`: `ApplyCrispData` gives a crisp problem, `ApplyFuzzyData` a
[fuzzy](../fuzzy.md) one. Because the problem type is part of the executor's type, a method only
accepts the kind of problem it was written for.

## Steps

A preprocessing step implements `IPreProcessingStep<TProblem, T>`. For a crisp problem it is
`ICrispPreProcessingStep<T>`, which fixes `TProblem` to `CrispMcdaProblem<T>`:

```csharp
public interface IPreProcessingStep<TProblem, T> : IPipelineStep<T>
    where TProblem : IMcdaProblem<T>
    where T : struct, IFloatingPointIeee754<T>
{
    Result<TProblem> Execute(TProblem problem);
}
```

It takes the problem (matrix and criteria) and returns a new one. The executor passes the output of
each step to the next, in the order the steps were added. If a step returns a failure, the remaining
steps and the method are skipped and `Execute` returns that failure.

Normalization is the only step at the moment. It comes with the `McdaToolkit` package and is added
with `ApplyNormalizationStep`. Registering your own step isn't possible: the method that adds steps
is internal.

## The method

The method is not a step. It is passed to `Execute`, runs once after all the steps, and receives the
prepared problem. Methods implement `IMcdaMethod<TProblem, T, TResult>`, usually through
`ICrispMcdaMethod<T, TResult>` for crisp problems or `IFuzzyMcdaMethod<T, TResult>` for fuzzy ones, and each one comes in its own package
with its own result type. The interface is public so you can hold and pass methods around, but its
`Execute` member is internal, so new methods can only come from the library itself.

## Validation

All validation happens in `Build()`, once. `Execute` doesn't check the input again; it relies on the
executor having been built from valid data. The checks are listed in
[Build and execute](./build-and-execute.mdx#build).

## State

The executor holds the original problem and the list of steps, and never changes them. Each step
returns a copy of the problem with the new matrix, so every `Execute` call starts from the same input
and gives the same result for the same method.
