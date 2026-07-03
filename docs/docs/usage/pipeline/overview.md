---
sidebar_position: 1
---

# Overview

The Pipeline is the central integration point for the entire MCDA process. Every stage of a decision analysis — from input data through method execution to the final ranking — flows through it.

## Quick example

```csharp
var matrix = new[,]
{
    { 20, 2, 30000 },
    { 15, 2.2, 32000 },
    { 18, 3, 32100 },
    { 23, 2.8, 28000 },
    { 30, 1.5, 29000 },
};
var pipelineExecutor = new PipelineBuilder<double>()
    .ApplyData(problem =>
    {
        problem.WithMatrix(matrix);
        problem.AddCriterion(c =>
        {
            c.WithName("Weight 1");
            c.WithType(CriterionType.Benefit);
            c.WithWeight(0.5);
        });
        problem.AddCriterion(c =>
        {
            c.WithName("Weight 2");
            c.WithType(CriterionType.Cost);
            c.WithWeight(0.2);
        });
        problem.AddCriterion(c =>
        {
            c.WithName("Weight 3");
            c.WithType(CriterionType.Cost);
            c.WithWeight(0.3);
        });
    })
    .ApplyNormalizationStep(configure => configure.WithMethod(NormalizationMethod.Vector))
    .Build();

var vikor = new VikorMethodBuilder<double>()
    .WithParameters(parameters => parameters.WithV(0.5))
    .Build();

if (!pipelineExecutor.IsSuccess(out var executor)) return;
var ranking = executor.Execute(vikor);
if (!ranking.IsSuccess(out var solved)) return;    // method + data passed at execution time
```

## Process-oriented design

The entire MCDA workflow is oriented around the Pipeline. Individual building blocks — data, normalizers, methods — exist to be composed into a pipeline, not used as standalone entry points.

## Motivation

The pipeline API was introduced to provide a structured way of defining and executing an MCDA workflow. Before its introduction, the evaluation process was assembled manually at each call site, which led to several limitations:

- **Lack of a common workflow.** Each evaluation defined its own execution sequence, making the overall process inconsistent across applications.
- **Implicit execution order.** The required order of operations was not enforced, allowing processing steps to be omitted or executed in an incorrect sequence.
- **Distributed orchestration.** Coordination between individual stages was handled by application code rather than encapsulated within the library.

The pipeline addresses these issues by representing the complete evaluation process as a single, configurable execution flow.

## Before Pipeline (≤ 4.x)

In versions prior to 5.0, the library did not provide a pipeline abstraction. Consumers were responsible for orchestrating every stage of the evaluation manually:

1. Prepare the decision problem.
2. Configure and instantiate an MCDA method.
3. Execute the method.
4. Retrieve and process the results.

Although functional, this approach provided no shared structure for expressing the workflow and relied entirely on the caller to coordinate each step correctly.

Starting with **version 5.0**, the Pipeline became the recommended way to define and execute an evaluation. It encapsulates the entire workflow in a single object, improving readability, maintainability, and extensibility.

If you are upgrading from an earlier version, see the [migration guide](../../migration/v5.md) for details about the changes and migration steps.
