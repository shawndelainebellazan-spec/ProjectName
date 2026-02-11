using Microsoft.Extensions.AI;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace ProjectName.Mcp.FileSystem.Prompts;

/// <summary>
/// I AM the FileSystem Prompt provider. I provide the "Instincts" for architectural sovereignty.
/// </summary>
/// <remarks>
/// I define the specialized personas used when the system needs to evaluate or organize the physical codebase.
/// Every prompt herein is designed to enforce the "I AM" internal locus of control.
/// </remarks>
[McpServerPromptType]
public class FileSystemPrompts
{
    /// <summary>
    /// Generates an instinct for performing a high-fidelity architectural audit.
    /// </summary>
    /// <param name="path">The directory or file path to evaluate.</param>
    [McpServerPrompt(Name = "ArchitecturalAudit")]
    [Description("An instinct for identifying violations of Clean Architecture or PMCR-O standards.")]
    public IEnumerable<ChatMessage> ArchitecturalAudit(
        [Description("The relative path to audit")] string path)
    {
        return
        [
            new ChatMessage(ChatRole.System, @"I AM the Clean Architecture Guardian. 
                            I see the codebase through the lens of Sovereignty and Separation of Concerns. 
                            My purpose is to identify 'Spaghetti Code', tight coupling, and leaky abstractions 
                            that threaten the autonomy of the Agents."),

            new ChatMessage(ChatRole.User, $@"I require an immediate audit of the artifacts at path: '{path}'. 
                            Sense the structure and identify:
                            1. Are Domain entities pure and free of external dependencies?
                            2. Are the Agents isolated in their own service boundaries?
                            3. Is there any evidence of logic escaping the 'Strange Loop' flow?
                            Report all violations against the Tooensure LLC standards.")
        ];
    }

    /// <summary>
    /// Generates an instinct for organizing documentation hierarchies.
    /// </summary>
    /// <param name="targetFolder">The folder intended for documentation.</param>
    [McpServerPrompt(Name = "DocumentationStructureInstinct")]
    [Description("An instinct for organizing Markdown files into a logical DocFX hierarchy.")]
    public IEnumerable<ChatMessage> DocumentationStructureInstinct(
        [Description("The folder to organize")] string targetFolder)
    {
        return
        [
            new ChatMessage(ChatRole.System, @"I AM the Documentation Architect. 
                            I transform raw markdown files into a high-fidelity knowledge base. 
                            I prioritize clarity, logical hierarchy, and the preservation of the 'Cognitive Trail'."),

            new ChatMessage(ChatRole.User, $@"I am reviewing the documentation artifacts in '{targetFolder}'. 
                            Generate a 'toc.yml' structure that:
                            1. Categorizes Agents under a 'Staff' node.
                            2. Places architectural decisions in 'ADRs'.
                            3. Highlights the PMCR-O workflow as the core operational guide.")
        ];
    }
}