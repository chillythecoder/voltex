using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Voltex.Core.Scripting;

public sealed record ScriptCompileResult(bool Success, byte[]? AssemblyBytes, IReadOnlyList<string> Diagnostics);

public sealed class CSharpScriptCompiler
{
    public ScriptCompileResult Compile(string source, string assemblyName = "VoltexGameScripts")
    {
        ArgumentNullException.ThrowIfNull(source);
        var references = new List<MetadataReference>();
        var trustedAssemblies = (AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string)?.Split(Path.PathSeparator) ?? [];
        foreach (var path in trustedAssemblies.Distinct(StringComparer.OrdinalIgnoreCase))
            if (File.Exists(path)) references.Add(MetadataReference.CreateFromFile(path));
        references.Add(MetadataReference.CreateFromFile(typeof(CSharpScriptCompiler).Assembly.Location));

        var syntaxTree = CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.Preview));
        var compilation = CSharpCompilation.Create(assemblyName,
            [syntaxTree], references,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, optimizationLevel: OptimizationLevel.Release));
        using var stream = new MemoryStream();
        var result = compilation.Emit(stream);
        var diagnostics = result.Diagnostics
            .Where(d => d.Severity is DiagnosticSeverity.Error or DiagnosticSeverity.Warning)
            .Select(d => d.ToString()).ToArray();
        return new ScriptCompileResult(result.Success, result.Success ? stream.ToArray() : null, diagnostics);
    }
}
