---
sidebar_position: 2
---

# Architecture

A pipeline consists of a sequence of operations represented by implementations of `IPipelineStep`. Each step belongs to one of two categories:

| Type | Purpose | Execution order | Cardinality |
|------|--------|----------------|-------------|
| **Preprocessing step** | Data transformation (e.g. import, normalization) | Executed in registration order | Multiple |
| **Terminal step** | Decision-making method | Executed after all preprocessing steps | Exactly one |

```mermaid
flowchart LR
    D([Input data])

    subgraph Preprocessing steps
        I[Importer]
        N[Normalizer]
        I --> N
    end

    M([Terminal step<br/>Decision method])
    R([Result])

    D --> I
    N --> M
    M --> R
```

## Preprocessing steps

Preprocessing steps form a sequential processing chain. Each step implements `IPreProcessingStep<T>` receives the output of the previous step, applies a transformation, and forwards the result to the next step.
The pipeline itself does not interpret the semantics of individual steps. It only enforces execution order based on registration.

## Applied data builder

After applying `ApplyData`, the builder transitions into an `AppliedDataPipelineBuilder<T>`. This represents a state in which the input data has already been bound to the pipeline configuration.

In this state, the builder exposes functionality for registering preprocessing steps that operate on the already defined dataset. This ensures that all preprocessing operations are explicitly associated with a dataset context, and cannot be configured independently of it.

As a result, preprocessing steps such as normalization, transformation, or feature preparation are applied in a controlled and predictable manner, directly within the context of the provided data.

## Terminal step

The terminal step is the decision method. It always runs last, after all preprocessing steps have completed, and receives the fully prepared matrix.

The method is not registered in the builder — it's passed directly to `Execute()` along with the data:

```csharp
var result = pipeline.Execute(method);
```

This means the same pipeline can run with different methods without rebuilding.

## Reusing a Pipeline

```csharp
var resultA = pipeline.Execute(methodA);
var resultB = pipeline.Execute(methodB);
```

Useful when comparing multiple scenarios or methods through the same preprocessing configuration.

:::warning
Changing preprocessing configuration requires rebuilding the pipeline. The builder does not expose mutation — all steps are fixed at `Build()` time.
:::

## Error handling

Data validation failures surface during `Execute()`. No state is retained between calls — a failed execution has no effect on the next one.
