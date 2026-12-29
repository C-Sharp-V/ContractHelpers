# C#V Contract Helpers

[![Build status](https://ci.appveyor.com/api/projects/status/p7su87xecj01tb2a?svg=true)](https://ci.appveyor.com/project/dlebansais/contracthelpers)
[![codecov](https://codecov.io/gh/C-Sharp-V/ContractHelpers/graph/badge.svg?token=TUkrUaR2UI)](https://codecov.io/gh/C-Sharp-V/ContractHelpers)
[![CodeFactor](https://www.codefactor.io/repository/github/c-sharp-v/contracthelpers/badge)](https://www.codefactor.io/repository/github/c-sharp-v/contracthelpers)
[![Mutation testing badge](https://img.shields.io/endpoint?style=flat&url=https%3A%2F%2Fbadge-api.stryker-mutator.io%2Fgithub.com%2FC-Sharp-V%2FContractHelpers%2Fmaster)](https://dashboard.stryker-mutator.io/reports/github.com/C-Sharp-V/ContractHelpers/master)
[![NuGet](https://img.shields.io/nuget/v/C-Sharp-V.ContractHelpers.svg)](https://www.nuget.org/packages/C-Sharp-V.ContractHelpers)

Helpers for the conditions of C#V contracts, such as `Proof.IsUnmodified(orders)`, which states that a method doesn't modify a collection.

```cs
/// <postcondition condition="Proof.IsUnmodified(orders)"/>
public static decimal Total(IReadOnlyCollection<Order> orders)
```

The package contains the source of the class `CSharpV.Contracts.Proof`, which declares the helpers. It is a dependency of the C#V tools: you don't have to reference it to use the helpers in your contracts.

The C#V tools don't support the helpers yet: see [CawdTranslation#105][specification], which specifies them.

## Usage

The helpers work only in the conditions of preconditions, postconditions and invariants. In normal code, the class `Proof` doesn't exist. They have no effect at runtime, and no `using` directive is needed.

They can be used whatever the version of C# and the target framework of your project.

## Helpers

| Helper | Meaning |
|---|---|
| `items.Content`, `span.Content` | The elements of a collection, an array or a span, as a sequence |
| `Proof.Split(text, separator)` | The parts of a text between separators |
| `Proof.ForAll(start, end, i => ...)` | The condition is true for every position from `start` to `end - 1` |
| `Proof.Exists(start, end, i => ...)` | The condition is true for at least one position from `start` to `end - 1` |
| `Proof.ForAllPairs(items, (x, y) => ...)` | The condition is true for every two elements, `x` being before `y` |
| `Proof.HasSameElements(items, other)` | Both collections have the same elements, the same number of times, in any order |
| `Proof.Fits(calculation)` | The exact result of the calculation is in the range of its type |
| `Proof.Succeeds(call)` | The method returns `true` for these arguments |
| `Proof.IsSafeCall(call)` | The call, with these arguments, doesn't throw an exception |

These helpers can only be used in postconditions:

| Helper | Meaning |
|---|---|
| `Proof.IsUnmodified(value)` | The value, and everything that can be reached from it, is the same as on entry |
| `Proof.ModifiesOnly(value1, value2, ...)` | No object that existed on entry has changed, except these |
| `Proof.IsNew(value)` | The object was created during the call |

### Elements

LINQ doesn't apply to spans. `Content` gives their elements:

```cs
/// <precondition condition="values.Content.All(x => x > 0)" cref="ArgumentException"/>
public static int Sum(ReadOnlySpan<int> values)
```

With an array or a collection, `old items.Content` is the sequence of the elements on entry, while `old items` is only the reference:

```cs
/// <postcondition condition="Proof.HasSameElements(items, old items.Content)"/>
/// <postcondition condition="Proof.ForAllPairs(items, (x, y) => x &lt;= y)"/>
public static void Sort(int[] items)
```

If the type of the value has its own member named `Content`, C# uses this member instead of the helper.

### Calculations

The calculation in `Fits` cannot overflow, so the condition doesn't need a larger type:

```cs
/// <precondition condition="Proof.Fits(left + right)" cref="OverflowException"/>
public static int Add(int left, int right)
```

Only the final result is compared with the range of the type.

### Calls

`Succeeds` uses the result of a method that the verifier cannot compute, such as a parser. A caller can satisfy the precondition by calling the method first:

```cs
/// <precondition condition="Proof.Succeeds(int.TryParse(text, out _))" cref="FormatException"/>
public static int ParseTwice(string text)
```

`IsSafeCall` is for methods that have no such version:

```cs
/// <precondition condition="Proof.IsSafeCall(new Regex(pattern))" cref="ArgumentException"/>
public static Filter CreateFilter(string pattern)
```

### Changes

`ModifiesOnly` lists what a method can change. The caller knows that all its other objects are the same:

| Condition | What can change |
|---|---|
| `Proof.ModifiesOnly()` | Only new objects |
| `Proof.ModifiesOnly(orders)` | The collection, but not the orders that it contains |
| `Proof.ModifiesOnly(orders.Content)` | The orders that the collection contains on entry, but not the collection |
| `Proof.ModifiesOnly(orders, orders.Content)` | Both |
| `Proof.ModifiesOnly(span)` | The positions of the span |

It takes up to 8 arguments. To list more objects, use a tuple, as in `Proof.ModifiesOnly(a, b, c, d, e, f, g, (h, i, j))`. A tuple cannot contain a span.

## For tools

`ProofSource.Text` is the source of the class. To bind a condition:

1. Parse the source with C# 14, whatever the version of the project.
2. Create a compilation with the references of the project, and reference it with `ToMetadataReference()`. Don't emit it: it has errors if the target framework has no spans, or doesn't support them as type arguments.
3. Bind the condition with a `using` directive for `ProofSource.NamespaceName`.
4. Ignore the errors that a feature is not available (CS8370, CS8936, CS9260 and others, depending on the version), or that the target runtime doesn't support by-ref-like generics (CS9240), when they are about a helper.

[specification]: https://github.com/C-Sharp-V/CawdTranslation/issues/105
