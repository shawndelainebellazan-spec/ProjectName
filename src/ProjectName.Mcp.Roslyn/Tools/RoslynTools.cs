using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace ProjectName.Mcp.Roslyn.Tools;

/// <summary>
/// I AM the Roslyn Toolset. I provide code analysis, compilation, and syntax manipulation capabilities.
/// </summary>
[McpServerToolType]
public class RoslynTools
{
    private readonly ILogger<RoslynTools> _logger;
    private readonly string _baseDirectory;

    public RoslynTools(ILogger<RoslynTools> logger, IConfiguration configuration)
    {
        _logger = logger;
        _baseDirectory = configuration["Roslyn:BaseDirectory"]
                         ?? Path.Combine(Directory.GetCurrentDirectory(), "..", "..");

        _logger.LogInformation("I AM the Roslyn Toolset. Initialized at: {BaseDirectory}", _baseDirectory);
    }

    [McpServerTool]
    [Description("Parse C# code and analyze its syntax tree structure.")]
    public async Task<string> ParseCSharpCode(
        [Description("C# source code to parse")] string sourceCode)
    {
        try
        {
            _logger.LogInformation("I am parsing C# code ({Length} chars)", sourceCode.Length);

            var tree = CSharpSyntaxTree.ParseText(sourceCode);
            var root = await tree.GetRootAsync();

            var analysis = new
            {
                success = true,
                has_errors = tree.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error),
                diagnostics = tree.GetDiagnostics().Select(d => new
                {
                    severity = d.Severity.ToString(),
                    message = d.GetMessage(),
                    location = d.Location.GetLineSpan().ToString()
                }).ToList(),
                syntax_tree = new
                {
                    root_kind = root.Kind().ToString(),
                    usings = root.DescendantNodes().OfType<UsingDirectiveSyntax>()
                        .Select(u => u.Name?.ToString()).ToList(),
                    namespaces = root.DescendantNodes().OfType<NamespaceDeclarationSyntax>()
                        .Select(n => n.Name.ToString()).ToList(),
                    classes = root.DescendantNodes().OfType<ClassDeclarationSyntax>()
                        .Select(c => new
                        {
                            name = c.Identifier.Text,
                            modifiers = c.Modifiers.ToString(),
                            base_types = c.BaseList?.Types.Select(t => t.ToString()).ToList()
                        }).ToList(),
                    interfaces = root.DescendantNodes().OfType<InterfaceDeclarationSyntax>()
                        .Select(i => i.Identifier.Text).ToList(),
                    methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                        .Select(m => new
                        {
                            name = m.Identifier.Text,
                            return_type = m.ReturnType.ToString(),
                            parameters = m.ParameterList.Parameters.Select(p =>
                                $"{p.Type} {p.Identifier}").ToList()
                        }).ToList()
                }
            };

            return JsonSerializer.Serialize(analysis, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse C# code");
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = ex.Message
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    [McpServerTool]
    [Description("Compile C# code in memory and return compilation diagnostics.")]
    public async Task<string> CompileCSharpCode(
        [Description("C# source code to compile")] string sourceCode,
        [Description("Assembly name for the compilation")] string assemblyName = "DynamicAssembly",
        [Description("Include standard references (mscorlib, System, etc.)")] bool includeStandardReferences = true)
    {
        try
        {
            _logger.LogInformation("I am compiling C# code: {AssemblyName}", assemblyName);

            var tree = CSharpSyntaxTree.ParseText(sourceCode);

            var references = new List<MetadataReference>();

            if (includeStandardReferences)
            {
                // Add standard .NET references
                var assemblyPath = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
                references.Add(MetadataReference.CreateFromFile(typeof(object).Assembly.Location));
                references.Add(MetadataReference.CreateFromFile(Path.Combine(assemblyPath, "System.Runtime.dll")));
                references.Add(MetadataReference.CreateFromFile(Path.Combine(assemblyPath, "System.Console.dll")));
                references.Add(MetadataReference.CreateFromFile(Path.Combine(assemblyPath, "System.Linq.dll")));
                references.Add(MetadataReference.CreateFromFile(Path.Combine(assemblyPath, "System.Collections.dll")));
            }

            var compilation = CSharpCompilation.Create(
                assemblyName,
                new[] { tree },
                references,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

            using var ms = new MemoryStream();
            var emitResult = compilation.Emit(ms);

            var result = new
            {
                success = emitResult.Success,
                assembly_name = assemblyName,
                diagnostics = emitResult.Diagnostics.Select(d => new
                {
                    severity = d.Severity.ToString(),
                    id = d.Id,
                    message = d.GetMessage(),
                    location = d.Location.GetLineSpan().ToString()
                }).ToList(),
                errors = emitResult.Diagnostics.Count(d => d.Severity == DiagnosticSeverity.Error),
                warnings = emitResult.Diagnostics.Count(d => d.Severity == DiagnosticSeverity.Warning),
                assembly_size_bytes = emitResult.Success ? ms.Length : 0,
                compiled_at = DateTimeOffset.UtcNow
            };

            return await Task.FromResult(JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Compilation failed");
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = ex.Message
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    [McpServerTool]
    [Description("Generate a syntax tree visualization for C# code.")]
    public async Task<string> GenerateSyntaxTreeVisualization(
        [Description("C# source code")] string sourceCode)
    {
        try
        {
            var tree = CSharpSyntaxTree.ParseText(sourceCode);
            var root = await tree.GetRootAsync();

            var visualization = new StringBuilder();
            VisualizeSyntaxNode(root, visualization, 0);

            return JsonSerializer.Serialize(new
            {
                success = true,
                syntax_tree_visualization = visualization.ToString()
            }, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate syntax tree visualization");
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = ex.Message
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    [McpServerTool]
    [Description("Extract all symbols (classes, methods, properties) from C# code.")]
    public async Task<string> ExtractSymbols(
        [Description("C# source code")] string sourceCode)
    {
        try
        {
            _logger.LogInformation("I am extracting symbols from C# code");

            var tree = CSharpSyntaxTree.ParseText(sourceCode);
            var root = await tree.GetRootAsync();

            var symbols = new
            {
                classes = root.DescendantNodes().OfType<ClassDeclarationSyntax>()
                    .Select(c => new
                    {
                        name = c.Identifier.Text,
                        modifiers = c.Modifiers.Select(m => m.Text).ToList(),
                        is_abstract = c.Modifiers.Any(m => m.IsKind(SyntaxKind.AbstractKeyword)),
                        is_sealed = c.Modifiers.Any(m => m.IsKind(SyntaxKind.SealedKeyword)),
                        base_list = c.BaseList?.Types.Select(t => t.ToString()).ToList() ?? new List<string>(),
                        properties = c.Members.OfType<PropertyDeclarationSyntax>()
                            .Select(p => new
                            {
                                name = p.Identifier.Text,
                                type = p.Type.ToString(),
                                modifiers = p.Modifiers.Select(m => m.Text).ToList(),
                                has_getter = p.AccessorList?.Accessors.Any(a => a.IsKind(SyntaxKind.GetAccessorDeclaration)) ?? false,
                                has_setter = p.AccessorList?.Accessors.Any(a => a.IsKind(SyntaxKind.SetAccessorDeclaration)) ?? false
                            }).ToList(),
                        methods = c.Members.OfType<MethodDeclarationSyntax>()
                            .Select(m => new
                            {
                                name = m.Identifier.Text,
                                return_type = m.ReturnType.ToString(),
                                modifiers = m.Modifiers.Select(mod => mod.Text).ToList(),
                                parameters = m.ParameterList.Parameters.Select(p => new
                                {
                                    name = p.Identifier.Text,
                                    type = p.Type?.ToString() ?? "unknown"
                                }).ToList()
                            }).ToList(),
                        fields = c.Members.OfType<FieldDeclarationSyntax>()
                            .SelectMany(f => f.Declaration.Variables.Select(v => new
                            {
                                name = v.Identifier.Text,
                                type = f.Declaration.Type.ToString(),
                                modifiers = f.Modifiers.Select(m => m.Text).ToList()
                            })).ToList()
                    }).ToList(),

                interfaces = root.DescendantNodes().OfType<InterfaceDeclarationSyntax>()
                    .Select(i => new
                    {
                        name = i.Identifier.Text,
                        members = i.Members.Count
                    }).ToList(),

                enums = root.DescendantNodes().OfType<EnumDeclarationSyntax>()
                    .Select(e => new
                    {
                        name = e.Identifier.Text,
                        members = e.Members.Select(m => m.Identifier.Text).ToList()
                    }).ToList(),

                records = root.DescendantNodes().OfType<RecordDeclarationSyntax>()
                    .Select(r => new
                    {
                        name = r.Identifier.Text,
                        modifiers = r.Modifiers.Select(m => m.Text).ToList()
                    }).ToList()
            };

            return JsonSerializer.Serialize(symbols, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to extract symbols");
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = ex.Message
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    [McpServerTool]
    [Description("Analyze code complexity metrics (cyclomatic complexity, lines of code, etc.).")]
    public async Task<string> AnalyzeCodeComplexity(
        [Description("C# source code")] string sourceCode)
    {
        try
        {
            var tree = CSharpSyntaxTree.ParseText(sourceCode);
            var root = await tree.GetRootAsync();

            var methods = root.DescendantNodes().OfType<MethodDeclarationSyntax>().ToList();

            var complexity = new
            {
                total_lines = sourceCode.Split('\n').Length,
                total_methods = methods.Count,
                method_metrics = methods.Select(m => new
                {
                    name = m.Identifier.Text,
                    lines_of_code = m.GetText().Lines.Count,
                    cyclomatic_complexity = CalculateCyclomaticComplexity(m),
                    parameter_count = m.ParameterList.Parameters.Count,
                    has_documentation = m.HasLeadingTrivia &&
                        m.GetLeadingTrivia().Any(t => t.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
                                                       t.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                }).ToList(),
                classes = root.DescendantNodes().OfType<ClassDeclarationSyntax>().Select(c => new
                {
                    name = c.Identifier.Text,
                    member_count = c.Members.Count,
                    lines_of_code = c.GetText().Lines.Count
                }).ToList()
            };

            return JsonSerializer.Serialize(complexity, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to analyze code complexity");
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = ex.Message
            }, new JsonSerializerOptions { WriteIndented = true });
        }
    }

    private void VisualizeSyntaxNode(SyntaxNode node, StringBuilder sb, int depth)
    {
        var indent = new string(' ', depth * 2);
        sb.AppendLine($"{indent}{node.Kind()} [{node.GetType().Name}]");

        foreach (var child in node.ChildNodes())
        {
            VisualizeSyntaxNode(child, sb, depth + 1);
        }
    }

    private int CalculateCyclomaticComplexity(MethodDeclarationSyntax method)
    {
        // Cyclomatic Complexity = Number of decision points + 1
        var decisionPoints = 0;

        decisionPoints += method.DescendantNodes().OfType<IfStatementSyntax>().Count();
        decisionPoints += method.DescendantNodes().OfType<WhileStatementSyntax>().Count();
        decisionPoints += method.DescendantNodes().OfType<ForStatementSyntax>().Count();
        decisionPoints += method.DescendantNodes().OfType<ForEachStatementSyntax>().Count();
        decisionPoints += method.DescendantNodes().OfType<CaseSwitchLabelSyntax>().Count();
        decisionPoints += method.DescendantNodes().OfType<CatchClauseSyntax>().Count();
        decisionPoints += method.DescendantNodes().OfType<ConditionalExpressionSyntax>().Count();
        decisionPoints += method.DescendantNodes().OfType<BinaryExpressionSyntax>()
            .Count(b => b.IsKind(SyntaxKind.LogicalAndExpression) || b.IsKind(SyntaxKind.LogicalOrExpression));

        return decisionPoints + 1;
    }
}