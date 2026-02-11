using System.ComponentModel;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using ProjectName.Mcp.Roslyn.Configuration;

namespace ProjectName.Mcp.Roslyn.Tools;

/// <summary>
/// I AM the Roslyn Toolset. I provide the "Hands" for code transformation and compilation.
/// </summary>
[McpServerToolType]
public class RoslynTools
{
    private readonly ILogger<RoslynTools> _logger;
    private readonly RoslynConfig _config;

    /// <summary>
    /// Initializes the Roslyn tools.
    /// </summary>
    public RoslynTools(ILogger<RoslynTools> logger, RoslynConfig config)
    {
        _logger = logger;
        _config = config;
    }

    /// <summary>
    /// Compiles C# code in-memory to check for errors.
    /// </summary>
    /// <param name="code">The raw C# source code.</param>
    /// <returns>A JSON report of the compilation results.</returns>
    [McpServerTool(Name = "CheckCompilation")]
    [Description("Compiles C# code in-memory to verify syntax and logic correctness.")]
    public async Task<string> CheckCompilation(
        [System.ComponentModel.Description("Full C# source code to verify")] string code)
    {
        _logger.LogInformation("I am performing an in-memory compilation check.");

        var syntaxTree = CSharpSyntaxTree.ParseText(code);
        var references = new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) };

        var compilation = CSharpCompilation.Create("AnalysisAssembly")
            .WithOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
            .AddReferences(references)
            .AddSyntaxTrees(syntaxTree);

        var diagnostics = compilation.GetDiagnostics();
        var errors = diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).ToList();

        var result = new
        {
            Success = !errors.Any(),
            ErrorCount = errors.Count,
            Details = errors.Select(e => e.GetMessage()).ToList()
        };

        return System.Text.Json.JsonSerializer.Serialize(result);
    }

    /// <summary>
    /// Formats C# code using standard conventions.
    /// </summary>
    /// <param name="code">The messy source code.</param>
    /// <returns>Formatted C# source code.</returns>
    [McpServerTool(Name = "FormatCode")]
    [Description("Applies standard C# formatting rules to the provided code.")]
    public Task<string> FormatCode([System.ComponentModel.Description("Source code to format")] string code)
    {
        var tree = CSharpSyntaxTree.ParseText(code);
        var root = tree.GetRoot();
        var formattedRoot = Microsoft.CodeAnalysis.Formatting.Formatter.Format(root, new AdhocWorkspace());
        return Task.FromResult(formattedRoot.ToFullString());
    }
}