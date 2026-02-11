using System.ComponentModel;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using ProjectName.Mcp.Roslyn.Configuration;

namespace ProjectName.Mcp.Roslyn.Resources;

/// <summary>
/// I AM the Roslyn Resources provider. I provide the "Senses" for code introspection.
/// </summary>
[McpServerResourceType]
public class RoslynResources
{
    private readonly RoslynConfig _config;

    /// <summary>
    /// Initializes the Roslyn resources.
    /// </summary>
    public RoslynResources(RoslynConfig config) => _config = config;

    /// <summary>
    /// Extracts a specific symbol (Class or Method) from a file.
    /// </summary>
    /// <param name="path">Path to the .cs file.</param>
    /// <param name="symbolName">Name of the class or method.</param>
    [McpServerResource(Name = "GetSymbol", UriTemplate = "symbol://{path}/{symbolName}")]
    [Description("Extract the specific source code of a class or method from a file.")]
    public async Task<ResourceContents> GetSymbol(string path, string symbolName)
    {
        var fullPath = _config.ValidatePath(path);
        var code = await File.ReadAllTextAsync(fullPath);
        var tree = CSharpSyntaxTree.ParseText(code);
        var root = await tree.GetRootAsync();

        var node = root.DescendantNodes()
            .FirstOrDefault(n => n is ClassDeclarationSyntax c && c.Identifier.Text == symbolName
                              || n is MethodDeclarationSyntax m && m.Identifier.Text == symbolName);

        return new TextResourceContents
        {
            Uri = $"symbol://{path}/{symbolName}",
            Text = node?.ToFullString() ?? $"[ERROR] Symbol '{symbolName}' not found in {path}.",
            MimeType = "text/x-csharp"
        };
    }

    /// <summary>
    /// Generates a text-based visualization of the Syntax Tree.
    /// </summary>
    /// <param name="path">Path to the .cs file.</param>
    [McpServerResource(Name = "GetSyntaxTree", UriTemplate = "syntax-tree://{path}")]
    [Description("Get a structural visualization of the C# Syntax Tree.")]
    public async Task<ResourceContents> GetSyntaxTree(string path)
    {
        var fullPath = _config.ValidatePath(path);
        var code = await File.ReadAllTextAsync(fullPath);
        var tree = CSharpSyntaxTree.ParseText(code);
        var root = await tree.GetRootAsync();

        // Simple visualization logic
        var sb = new System.Text.StringBuilder();
        foreach (var node in root.DescendantNodes().Take(20))
        {
            sb.AppendLine($"{new string(' ', node.Ancestors().Count() * 2)} {node.Kind()}");
        }

        return new TextResourceContents
        {
            Uri = $"syntax-tree://{path}",
            Text = sb.ToString(),
            MimeType = "text/plain"
        };
    }
}