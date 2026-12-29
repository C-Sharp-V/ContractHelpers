namespace CSharpV.Contracts.Test;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Emit;
using Microsoft.CodeAnalysis.Operations;
using NUnit.Framework;

// Binds conditions as the C#V tools do: the class is compiled separately with C# 14, and the compilation of the project references it.
internal static class Binding
{
    private static readonly CSharpCompilationOptions Options = new(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable);

    public static List<MetadataReference> CurrentFramework { get; } = [.. GetPlatformAssemblies().Select(p => MetadataReference.CreateFromFile(p))];

    public static CSharpCompilation CompileHelpers(IEnumerable<MetadataReference> references)
    {
        CSharpParseOptions ParseOptions = new(LanguageVersion.CSharp14, DocumentationMode.Diagnose);
        SyntaxTree Tree = CSharpSyntaxTree.ParseText(ProofSource.Text, ParseOptions);

        return CSharpCompilation.Create("CSharpV.ContractHelpers.Source", [Tree], references, Options);
    }

    // The parameters are written in the source of the method that contains the condition. The errors are those of the method, not those of the helpers.
    public static bool IsBound(string parameters, string condition, LanguageVersion version, IEnumerable<MetadataReference> references, out List<string> ErrorList)
    {
        List<MetadataReference> ReferenceList = [.. references];
        string Source = $$"""
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using CSharpV.Contracts;

            public class Sample
            {
                public bool Run({{parameters}})
                {
                    return {{condition}};
                }
            }
            """;

        SyntaxTree Tree = CSharpSyntaxTree.ParseText(Source, new CSharpParseOptions(version));
        CSharpCompilationOptions ProjectOptions = Options.WithNullableContextOptions(NullableContextOptions.Disable);
        CSharpCompilation Project = CSharpCompilation.Create("TestAssembly", [Tree], [.. ReferenceList, CompileHelpers(ReferenceList).ToMetadataReference()], ProjectOptions);
        SemanticModel Model = Project.GetSemanticModel(Tree);
        ReturnStatementSyntax Statement = Tree.GetRoot().DescendantNodes().OfType<ReturnStatementSyntax>().Single();

        ErrorList = [.. Model.GetDiagnostics().Where(p => p.Severity == DiagnosticSeverity.Error).Select(p => p.Id).Distinct()];

        return Statement.Expression is ExpressionSyntax Expression &&
               Model.GetOperation(Expression) is IOperation Operation &&
               !Operation.DescendantsAndSelf().Any(p => p.Kind is OperationKind.Invalid or OperationKind.None);
    }

    public static Assembly Emit(CSharpCompilation compilation)
    {
        using MemoryStream Stream = new();
        EmitResult Result = compilation.Emit(Stream);

        Assert.That(Result.Diagnostics, Is.Empty);

        return Assembly.Load(Stream.ToArray());
    }

    private static string[] GetPlatformAssemblies()
        => AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") is string Paths ? Paths.Split(Path.PathSeparator) : [];
}
