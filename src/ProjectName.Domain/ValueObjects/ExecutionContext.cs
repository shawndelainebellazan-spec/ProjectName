using System.Text.Json.Serialization;

namespace ProjectName.Domain.ValueObjects;

public sealed record ExecutionContext
{
    [JsonPropertyName("current_phase")]
    public required string CurrentPhase { get; init; }

    [JsonPropertyName("iteration_number")]
    public required int IterationNumber { get; init; }

    [JsonPropertyName("started_at")]
    public required DateTimeOffset StartedAt { get; init; }

    [JsonPropertyName("last_iteration_at")]
    public DateTimeOffset? LastIterationAt { get; init; }

    [JsonPropertyName("token_budget_remaining")]
    public required int TokenBudgetRemaining { get; init; }

    [JsonPropertyName("total_tokens_used")]
    public int TotalTokensUsed { get; init; } = 0;

    [JsonPropertyName("execution_mode")]
    public required string ExecutionMode { get; init; }

    [JsonPropertyName("max_iterations")]
    public int MaxIterations { get; init; } = 3;
}