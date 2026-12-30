---
sidebar_position: 1
---

import ExtensionPackages from '@site/src/components/ExtensionPackages';

# Overview

The library is split into NuGet packages. `McdaToolkit` holds the pipeline, input validation and normalization, and every project needs it. Each decision method is a separate package on top of it, so you install only the methods you use.

<ExtensionPackages />

A method package depends on `McdaToolkit`, so installing the method alone brings in the core as well. Method packages add no other dependencies.

A fuzzy method depends on `McdaToolkit.Fuzzy` instead, which holds the [fuzzy numbers and the fuzzy pipeline](../usage/fuzzy.md) and depends on `McdaToolkit` in turn. Like `McdaToolkit`, it is not something you install on its own: it comes with the method.

How a method is built and run is on [Algorithms](./algorithms/overview.mdx); each method's page covers its parameters and result.

## Planned packages

Importers (reading the decision matrix from CSV, JSON or XML) and exporters (writing results to those formats) are planned as separate packages. They are not released yet, and their pages will be filled in when they are.
