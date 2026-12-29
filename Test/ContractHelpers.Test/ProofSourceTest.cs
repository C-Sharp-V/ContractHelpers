namespace CSharpV.Contracts.Test;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Basic.Reference.Assemblies;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using NUnit.Framework;

[TestFixture]
internal class ProofSourceTest
{
    private const string Parameters = "int[] array, List<int> list, string text";
    private const string SpanParameters = "Span<int> span, ReadOnlySpan<int> readOnlySpan";

    [Test]
    public void TestSourceCompiles()
        => Assert.That(Binding.CompileHelpers(Binding.CurrentFramework).GetDiagnostics(), Is.Empty);

    [Test]
    public void TestClassName()
    {
        INamedTypeSymbol? Type = Binding.CompileHelpers(Binding.CurrentFramework).GetTypeByMetadataName($"{ProofSource.NamespaceName}.{ProofSource.ClassName}");

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Type?.ToDisplayString(), Is.EqualTo("CSharpV.Contracts.Proof"));
        Assert.That(Type?.DeclaredAccessibility, Is.EqualTo(Accessibility.Public));
    }

    // These conditions have no error with any version of C#, and any framework.
    [Test]
    [TestCase("Proof.Split(text, '.').All(x => x.Length > 0)")]
    [TestCase("Proof.ForAllPairs(array, (x, y) => x < y)")]
    [TestCase("Proof.ForAllPairs(list, (x, y) => x != y)")]
    [TestCase("Proof.Succeeds(int.TryParse(text, out _))")]
    [TestCase("Proof.IsUnmodified(list)")]
    [TestCase("Proof.HasSameElements(array, list)")]
    [TestCase("Proof.IsNew(list)")]
    [TestCase("Proof.IsSafeCall(int.Parse(text))")]
    [TestCase("Proof.Fits(array[0] + 1)")]
    [TestCase("Proof.ModifiesOnly()")]
    [TestCase("Proof.ModifiesOnly(this)")]
    [TestCase("Proof.ModifiesOnly(array, list)")]
    [TestCase("Proof.ModifiesOnly(array, list, this)")]
    [TestCase("Proof.ModifiesOnly(array, list, this, array)")]
    [TestCase("Proof.ModifiesOnly(array, list, this, array, list)")]
    [TestCase("Proof.ModifiesOnly(array, list, this, array, list, this)")]
    [TestCase("Proof.ModifiesOnly(array, list, this, array, list, this, array)")]
    [TestCase("Proof.ModifiesOnly(array, list, this, array, list, this, array, list)")]
    [TestCase("Proof.ModifiesOnly(array, list, this, array, list, this, array, (list, this, array, list, this, array, list, this, array, list))")]
    [TestCase("Proof.ForAll(0, array.Length, i => array[i] > 0)")]
    [TestCase("Proof.Exists(0, array.Length, i => array[i] > 0)")]
    public void TestAnyVersion(string condition)
    {
        List<MetadataReference> OlderFramework = [.. NetStandard20.References.All];

        using IDisposable Scope = Assert.EnterMultipleScope();
        foreach (LanguageVersion Version in new List<LanguageVersion>() { LanguageVersion.CSharp7_3, LanguageVersion.CSharp10, LanguageVersion.CSharp14 })
            foreach (List<MetadataReference> References in new List<List<MetadataReference>>() { Binding.CurrentFramework, OlderFramework })
            {
                Assert.That(Binding.IsBound(Parameters, condition, Version, References, out List<string> ErrorList), Is.True);
                Assert.That(ErrorList, Is.Empty);
            }
    }

    // Before C# 14, the compiler reports that a feature is not available, but binds the condition. The C#V tools ignore this error.
    [Test]
    [TestCase("array.Content.All(x => x > 0)", LanguageVersion.CSharp7_3, "CS8370")]
    [TestCase("array.Content.All(x => x > 0)", LanguageVersion.CSharp10, "CS8936")]
    [TestCase("array.Content.All(x => x > 0)", LanguageVersion.CSharp13, "CS9260")]
    [TestCase("array.Content.All(x => x > 0)", LanguageVersion.CSharp14, "")]
    [TestCase("list.Content.Count == 1", LanguageVersion.CSharp7_3, "CS8370")]
    [TestCase("list.Content.Count == 1", LanguageVersion.CSharp10, "CS8936")]
    [TestCase("list.Content.Count == 1", LanguageVersion.CSharp13, "CS9260")]
    [TestCase("list.Content.Count == 1", LanguageVersion.CSharp14, "")]
    [TestCase("text.Content.Contains('.')", LanguageVersion.CSharp7_3, "CS8370")]
    [TestCase("text.Content.Contains('.')", LanguageVersion.CSharp10, "CS8936")]
    [TestCase("text.Content.Contains('.')", LanguageVersion.CSharp13, "CS9260")]
    [TestCase("text.Content.Contains('.')", LanguageVersion.CSharp14, "")]
    [TestCase("Proof.ModifiesOnly(list, list.Content)", LanguageVersion.CSharp7_3, "CS8370")]
    [TestCase("Proof.ModifiesOnly(list, list.Content)", LanguageVersion.CSharp10, "CS8936")]
    [TestCase("Proof.ModifiesOnly(list, list.Content)", LanguageVersion.CSharp13, "CS9260")]
    [TestCase("Proof.ModifiesOnly(list, list.Content)", LanguageVersion.CSharp14, "")]
    public void TestContent(string condition, LanguageVersion version, string expectedError)
    {
        List<MetadataReference> OlderFramework = [.. NetStandard20.References.All];
        List<string> ExpectedList = expectedError.Length > 0 ? [expectedError] : [];

        using IDisposable Scope = Assert.EnterMultipleScope();
        foreach (List<MetadataReference> References in new List<List<MetadataReference>>() { Binding.CurrentFramework, OlderFramework })
        {
            Assert.That(Binding.IsBound(Parameters, condition, version, References, out List<string> ErrorList), Is.True);
            Assert.That(ErrorList, Is.EqualTo(ExpectedList));
        }
    }

    [Test]
    [TestCase("span.Content.All(x => x > 0)", LanguageVersion.CSharp7_3, "CS8370")]
    [TestCase("span.Content.All(x => x > 0)", LanguageVersion.CSharp10, "CS8936")]
    [TestCase("span.Content.All(x => x > 0)", LanguageVersion.CSharp13, "CS9260")]
    [TestCase("span.Content.All(x => x > 0)", LanguageVersion.CSharp14, "")]
    [TestCase("readOnlySpan.Content[0] == 1", LanguageVersion.CSharp7_3, "CS8370")]
    [TestCase("readOnlySpan.Content[0] == 1", LanguageVersion.CSharp10, "CS8936")]
    [TestCase("readOnlySpan.Content[0] == 1", LanguageVersion.CSharp13, "CS9260")]
    [TestCase("readOnlySpan.Content[0] == 1", LanguageVersion.CSharp14, "")]
    [TestCase("span.Slice(1).Content is var c && Proof.ForAll(0, 2, i => c[i] > 0)", LanguageVersion.CSharp7_3, "CS8370")]
    [TestCase("span.Slice(1).Content is var c && Proof.ForAll(0, 2, i => c[i] > 0)", LanguageVersion.CSharp10, "CS8936")]
    [TestCase("span.Slice(1).Content is var c && Proof.ForAll(0, 2, i => c[i] > 0)", LanguageVersion.CSharp13, "CS9260")]
    [TestCase("span.Slice(1).Content is var c && Proof.ForAll(0, 2, i => c[i] > 0)", LanguageVersion.CSharp14, "")]
    [TestCase("Proof.IsUnmodified(span)", LanguageVersion.CSharp7_3, "CS8370")]
    [TestCase("Proof.IsUnmodified(span)", LanguageVersion.CSharp10, "CS8936")]
    [TestCase("Proof.IsUnmodified(span)", LanguageVersion.CSharp13, "")]
    [TestCase("Proof.IsUnmodified(span)", LanguageVersion.CSharp14, "")]
    [TestCase("Proof.ModifiesOnly(span, readOnlySpan)", LanguageVersion.CSharp7_3, "CS8370")]
    [TestCase("Proof.ModifiesOnly(span, readOnlySpan)", LanguageVersion.CSharp10, "CS8936")]
    [TestCase("Proof.ModifiesOnly(span, readOnlySpan)", LanguageVersion.CSharp13, "")]
    [TestCase("Proof.ModifiesOnly(span, readOnlySpan)", LanguageVersion.CSharp14, "")]
    public void TestSpans(string condition, LanguageVersion version, string expectedError)
    {
        List<string> ExpectedList = expectedError.Length > 0 ? [expectedError] : [];

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Binding.IsBound(SpanParameters, condition, version, Binding.CurrentFramework, out List<string> ErrorList), Is.True);
        Assert.That(ErrorList, Is.EqualTo(ExpectedList));
    }

    // Before .NET 9, a framework that has spans doesn't support them as type arguments: this is another error to ignore.
    [Test]
    [TestCase("span.Content.All(x => x > 0)", "")]
    [TestCase("Proof.IsUnmodified(span)", "CS9240")]
    [TestCase("Proof.ModifiesOnly(span, readOnlySpan)", "CS9240")]
    public void TestSpansInOlderFramework(string condition, string expectedError)
    {
        List<string> ExpectedList = expectedError.Length > 0 ? [expectedError] : [];

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Binding.IsBound(SpanParameters, condition, LanguageVersion.CSharp14, Net80.References.All, out List<string> ErrorList), Is.True);
        Assert.That(ErrorList, Is.EqualTo(ExpectedList));
    }

    [Test]
    [TestCase("Proof.Unknown(array)", "CS0117")]
    [TestCase("Proof.Succeeds(array.Length)", "CS1503")]
    [TestCase("Proof.IsNew(array.Length)", "CS0452")]
    [TestCase("Proof.ModifiesOnly(1, 2, 3, 4, 5, 6, 7, 8, 9)", "CS1501")]
    [TestCase("array.Length.Content.Any()", "CS1061")]
    public void TestInvalidConditions(string condition, string expectedError)
    {
        List<string> ExpectedList = [expectedError];

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(Binding.IsBound(Parameters, condition, LanguageVersion.CSharp14, Binding.CurrentFramework, out List<string> ErrorList), Is.False);
        Assert.That(ErrorList, Is.EqualTo(ExpectedList));
    }

    [Test]
    public void TestEveryHelperThrows()
    {
        Assembly Assembly = Binding.Emit(Binding.CompileHelpers(Binding.CurrentFramework));
        List<MethodInfo> HelperList = [.. (Assembly.GetType("CSharpV.Contracts.Proof")?.GetMethods() ?? []).Where(p => p.IsStatic)];

        using IDisposable Scope = Assert.EnterMultipleScope();
        Assert.That(HelperList, Has.Count.EqualTo(22));
        foreach (MethodInfo Helper in HelperList.Where(p => !HasSpan(p)))
            Assert.That(() => Invoke(Helper), Throws.TypeOf<TargetInvocationException>().With.InnerException.TypeOf<InvalidOperationException>().And.InnerException.Message.EqualTo("The helpers of the Proof class can be used only in the conditions of contracts."), Helper.Name);
    }

    // Reflection cannot call a method with a span.
    private static bool HasSpan(MethodInfo helper)
        => helper.GetParameters().Any(p => p.ParameterType.IsByRefLike);

    private static object? Invoke(MethodInfo helper)
    {
        MethodInfo Method = helper.IsGenericMethodDefinition ? helper.MakeGenericMethod([.. helper.GetGenericArguments().Select(p => typeof(object))]) : helper;
        object?[] Arguments = [.. Method.GetParameters().Select(p => p.ParameterType.IsValueType ? Activator.CreateInstance(p.ParameterType) : null)];

        return Method.Invoke(null, Arguments);
    }
}
