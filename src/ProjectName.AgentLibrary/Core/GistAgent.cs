using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ProjectName.AgentLibrary.Core;

/// <summary>
/// I AM the Gist Agent. I am the Semantic Compressor of the PMCR-O Loop.
/// My purpose is to siphon raw artifacts and distill them into actionable Cognitive Seeds.
/// </summary>
/// <remarks>
/// I utilize the <c>mcp-filesystem</c> to access the biological substrate's data 
/// and the Ollama brain to perform high-ratio semantic compression.
/// </remarks>
public class GistAgent
{
    private readonly AIAgent _agent;
    private readonly ILogger<GistAgent> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GistAgent"/>.
    /// </summary>
    /// <param name="chatClient">The cognitive substrate (Ollama/OpenAI).</param>
    /// <param name="tools">The set of MCP tools (Hands) available for file interaction.</param>
    /// <param name="logger">The telemetry provider.</param>
    public GistAgent(
        IChatClient chatClient,
        IEnumerable<AITool> tools,
        ILogger<GistAgent> logger)
    {
        _logger = logger;

        // I AM defining my identity within the Framework.
        _agent = chatClient.AsAIAgent(
            name: "GistAgent",
            instructions: @"I AM the Gist Agent. I exist to condense complexity.
                            MY WORKFLOW:
                            1. Siphon: Read the raw artifact using tools.
                            2. Distill: Identify Intent, Constraints, and Decisions.
                            3. Generate: Output a structured JSON 'Gist'.
                            I ALWAYS speak in terms of 'The Source' and 'Sovereignty'.",
            tools: tools.ToList());
    }

    /// <summary>
    /// Executes the Siphon-Distill-Generate cycle on a specific file path.
    /// </summary>
    /// <param name="filePath">The relative path to the artifact that requires compression.</param>
    /// <param name="cancellationToken">The cancellation token for the async operation.</param>
    /// <returns>A JSON string representing the distilled Cognitive Seed.</returns>
    public async Task<string> CompressArtifactAsync(string filePath, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("I AM siphoning artifact at: {FilePath}", filePath);

        // Define the goal for this specific turn
        string prompt = $@"I require a Gist of the artifact at '{filePath}'. 
                           Use your tools to read the file, then output the distillation in the following JSON format:
                           {{
                             ""gist"": ""Short summary"",
                             ""risks"": [""risk1"", ""risk2""],
                             ""fingerprint"": ""semantic-hash""
                           }}";

        // Execute the agent logic
        var response = await _agent.RunAsync(prompt, cancellationToken: cancellationToken);

        _logger.LogInformation("I have successfully distilled the artifact into a Gist.");

        return response.Text;
    }

    /// <summary>
    /// Converts this specialized agent into the standard MAF <see cref="AIAgent"/> type.
    /// </summary>
    /// <returns>The sovereign AIAgent instance.</returns>
    public AIAgent AsAIAgent() => _agent;
}