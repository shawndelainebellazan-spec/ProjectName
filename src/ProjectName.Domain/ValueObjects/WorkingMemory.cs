using System.Text.Json.Serialization;

namespace ProjectName.Domain.ValueObjects;

public sealed record WorkingMemory
{
    [JsonPropertyName("current_goal")]
    public required string CurrentGoal { get; init; }

    [JsonPropertyName("active_constraints")]
    public required List<string> ActiveConstraints { get; init; }

    [JsonPropertyName("available_tools")]
    public required List<string> AvailableTools { get; init; }

    [JsonPropertyName("intermediate_results")]
    public required Dictionary<string, object> IntermediateResults { get; init; }

    [JsonPropertyName("context_state")]
    public required Dictionary<string, object> ContextState { get; init; }
}