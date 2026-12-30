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
| `.ApplyData(…)` | `AppliedDataPipelineBuilder<T>` |
| `.Build()` | `Result<PipelineExecutor<T>>` |
| `.Execute(method)` | `Result<McdaSolved<T, TResult>>` |

Steps can only be added after `ApplyData`, because they work on the data, and there is no way to add
a step to a built executor. `Execute` can be called as many times as you like.

## Steps

A preprocessing step implements `IPreProcessingStep<T>`:

```csharp
public interface IPreProcessingStep<T> : IPipelineStep<T>
    where T : struct, IFloatingPointIeee754<T>
{
    Result<McdaProblem<T>> Execute(McdaProblem<T> problem);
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
prepared problem. Methods implement `IMcdaMethod<T, TResult>`, and each one comes in its own package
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
