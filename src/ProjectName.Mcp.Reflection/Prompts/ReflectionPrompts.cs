using System.ComponentModel;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;

namespace ProjectName.Mcp.Reflection.Prompts;

/// <summary>
/// I AM the Reflection Prompt provider. I provide the "Instincts" for interpreting system metadata.
/// </summary>
[McpServerPromptType]
public class ReflectionPrompts
{
    /// <summary>
    /// Creates a prompt to explain the public API surface of an assembly.
    /// </summary>
    [McpServerPrompt(Name = "ExplainPublicInterface")]
    [Description("An instinct for summarizing the entry points and capabilities of a compiled library.")]
    public IEnumerable<ChatMessage> ExplainPublicInterface(
        [System.ComponentModel.Description("Path to the assembly")] string path)
    {
        return
        [
            new ChatMessage(ChatRole.System, "You are a Technical Documentarian. You excel at explaining complex API surfaces."),
            new ChatMessage(ChatRole.User, $"I need a summary of the public interface for the assembly at '{path}'. Identify the primary service classes and their intended usage based on the assembly analysis.")
        ];
    }
}