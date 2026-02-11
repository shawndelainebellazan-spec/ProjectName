using System.ComponentModel;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;

namespace ProjectName.Mcp.Cecil.Prompts;

/// <summary>
/// I AM the Cecil Prompts provider. I provide the "Instincts" for bytecode analysis.
/// </summary>
[McpServerPromptType]
public class CecilPrompts
{
    /// <summary>
    /// Creates a prompt to analyze IL code for performance bottlenecks like boxing/unboxing.
    /// </summary>
    /// <param name="methodName">The method to analyze.</param>
    [McpServerPrompt(Name = "AnalyzeILPerformance")]
    [Description("An instinct for identifying performance issues at the bytecode level.")]
    public IEnumerable<ChatMessage> AnalyzeILPerformance(
        [System.ComponentModel.Description("The name of the method to analyze")] string methodName)
    {
        return
        [
            new ChatMessage(ChatRole.System, "You are a Bytecode Performance Expert. You analyze IL instructions for hidden costs."),
            new ChatMessage(ChatRole.User, $"I need a performance audit of the method '{methodName}'. Look specifically for 'box' and 'unbox' instructions that indicate unnecessary heap allocations.")
        ];
    }
}