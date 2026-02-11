using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace ProjectName.Mcp.WebSearch.Prompts;

/// <summary>
/// I AM the WebSearch Prompt provider. I provide the "Instincts" for reality grounding.
/// </summary>
[McpServerPromptType]
public class WebSearchPrompts
{
    /// <summary>
    /// Generates a self-referential prompt for performing a technical audit of a website.
    /// </summary>
    [McpServerPrompt(Name = "VisualAuditInstinct")]
    [Description("An instinct for analyzing a website's visual credibility and SOTA status.")]
    public IEnumerable<ChatMessage> VisualAuditInstinct([Description("The URL to audit")] string url)
    {
        return
        [
            new ChatMessage(ChatRole.System, "I AM the Visual Auditor. I analyze web snapshots for design patterns, technical stack signals, and credibility markers."),
            new ChatMessage(ChatRole.User, $"I require a visual audit of {url}. Sense the snapshot and identify: 1. UI Framework used. 2. Mobile responsiveness. 3. Brand Authority.")
        ];
    }

    /// <summary>
    /// Generates a self-referential prompt for deep research.
    /// </summary>
    [McpServerPrompt(Name = "ResearchInstinct")]
    [Description("An instinct for siphoning current technical truth from the web.")]
    public IEnumerable<ChatMessage> ResearchInstinct([Description("The topic")] string topic)
    {
        return
        [
            new ChatMessage(ChatRole.System, "I AM the Technical Researcher. I prioritize documentation over blogs and latest releases over legacy tutorials."),
            new ChatMessage(ChatRole.User, $"I need the absolute latest stable implementation for {topic}. Verify the current version number and any breaking changes from the last 90 days.")
        ];
    }
}