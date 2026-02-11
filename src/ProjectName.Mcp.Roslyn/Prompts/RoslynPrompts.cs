using System.ComponentModel;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;

namespace ProjectName.Mcp.Roslyn.Prompts;

/// <summary>
/// I AM the Roslyn Prompts provider. I provide the "Instincts" for refactoring, debugging, and documentation.
/// </summary>
[McpServerPromptType]
public class RoslynPrompts
{
    /// <summary>
    /// Creates a prompt to refactor a specific method for better performance or readability.
    /// </summary>
    /// <param name="symbolName">The method name to refactor.</param>
    [McpServerPrompt(Name = "RefactorLogic")]
    [Description("An instinct for identifying code smells and refactoring logic.")]
    public IEnumerable<ChatMessage> RefactorLogic(
        [System.ComponentModel.Description("The name of the method to refactor")] string symbolName)
    {
        return
        [
            new ChatMessage(ChatRole.System, "You are a Roslyn Code Architect. You think in syntax nodes and optimization patterns."),
            new ChatMessage(ChatRole.User, $"I need a refactor for the symbol '{symbolName}'. Analyze its cyclomatic complexity and suggest a cleaner implementation using modern C# features.")
        ];
    }

    /// <summary>
    /// I AM the Documentation Instinct. I provide the template for transforming code into DocFX Markdown.
    /// </summary>
    /// <param name="symbolName">The class or method to document.</param>
    [McpServerPrompt(Name = "GenerateScribeReport")]
    [Description("An instinct for the DocuAgent to generate high-fidelity technical documentation.")]
    public IEnumerable<ChatMessage> GenerateScribeReport(
        [System.ComponentModel.Description("The name of the symbol to document")] string symbolName)
    {
        return
        [
            new ChatMessage(ChatRole.System, "I AM the Scribe's Instinct. I translate Roslyn syntax trees into human-readable Markdown."),
            new ChatMessage(ChatRole.User, $"Analyze the symbol '{symbolName}'. Generate a DocFX-ready Markdown report including: " +
                                           "1. A high-level Summary. " +
                                           "2. Parameter descriptions. " +
                                           "3. Exception documentation. " +
                                           "4. A 'Sovereignty' section explaining the agent's role if applicable.")
        ];
    }
}