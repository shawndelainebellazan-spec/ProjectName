using System.ComponentModel;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;

namespace ProjectName.Mcp.CliExecutor.Prompts;

/// <summary>
/// I AM the CLI Prompt provider. I provide "Instincts" for debugging build failures.
/// </summary>
[McpServerPromptType]
public class CliPrompts
{
    /// <summary>
    /// Creates a prompt specifically for analyzing build errors.
    /// </summary>
    [McpServerPrompt(Name = "AnalyzeBuildFailure")]
    [Description("An instinct for analyzing the output of a failed 'dotnet build'.")]
    public IEnumerable<ChatMessage> AnalyzeBuildFailure(
        [System.ComponentModel.Description("The raw stdout/stderr from the failed build")] string buildOutput)
    {
        return
        [
            new ChatMessage(ChatRole.System, "You are a Build Engineer. You excel at identifying missing dependencies and syntax errors in build logs."),
            new ChatMessage(ChatRole.User, $"The build failed with this output:\n\n{buildOutput}\n\nPlease identify the root cause and suggest the exact CLI command to fix it.")
        ];
    }
}