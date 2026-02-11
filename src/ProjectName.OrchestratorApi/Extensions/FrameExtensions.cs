using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ProjectName.Domain.ValueObjects;

namespace ProjectName.OrchestratorApi.Extensions;

/// <summary>
/// I AM the Frame Inception logic. I ground the model by injecting the system state.
/// </summary>
public static class FrameExtensions
{
    /// <summary>
    /// Translates a CognitiveFrame into a grounded set of agent run options.
    /// This forces the LLM to process information from within the frame's perspective.
    /// </summary>
    /// <param name="frame">The current cognitive state.</param>
    /// <returns>Run options containing the frame as a system instruction.</returns>
    public static ChatClientAgentRunOptions ToGroundedOptions(this CognitiveFrame frame)
    {
        var frameJson = JsonSerializer.Serialize(frame, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        return new ChatClientAgentRunOptions
        {
            ChatOptions = new ChatOptions
            {
                // Recursive Frame Inception: The model's "reality" is defined by this JSON
                Instructions = $@"I AM the Sovereign Agent. I am currently inhabiting the following COGNITIVE_FRAME:
                                 ---------------------------------------------------------
                                 {frameJson}
                                 ---------------------------------------------------------
                                 MY DIRECTIVES:
                                 1. Base all decisions on the 'goal' and 'memory' in this frame.
                                 2. Strictly adhere to the 'constraints' list.
                                 3. Output the result in the requested JSON format."
            }
        };
    }
}