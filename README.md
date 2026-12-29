# C#V Contract Helpers

This package will declare the class `Proof`: helpers for the conditions of C#V contracts (preconditions, postconditions and invariants) that state stronger properties than plain C# can, such as a collection that is not modified:

```cs
/// <postcondition condition="Proof.IsUnmodified(orders)"/>
public static decimal Total(IReadOnlyCollection<Order> orders)
```

The helpers work only in contract conditions, not in normal code. The package is used by the C#V tools: a project that contains contracts doesn't reference it.

The package is not available yet. The helpers are specified in [CawdTranslation#105](https://github.com/C-Sharp-V/CawdTranslation/issues/105).
