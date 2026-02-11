using System.Text.Json.Serialization;

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// Tracks the operational parameters of the current execution cycle.
/// </summary>
public sealed record ExecutionContext
{
    /// <summary>The current phase of the PMCR-O loop (Plan, Make, Check, Reflect).</summary>
    [JsonPropertyName("current_phase")]
    public required string CurrentPhase { get; init; }

    /// <summary>The current iteration count within the loop.</summary>
    [JsonPropertyName("iteration_number")]
    public required int IterationNumber { get; init; }

    /// <summary>Timestamp when the cycle began.</summary>
    [JsonPropertyName("started_at")]
    public required DateTimeOffset StartedAt { get; init; }

    /// <summary>Remaining tokens allowed for this cycle to prevent runaway costs.</summary>
    [JsonPropertyName("token_budget_remaining")]
    public required int TokenBudgetRemaining { get; init; }

    /// <summary>Accumulated token usage.</summary>
    [JsonPropertyName("total_tokens_used")]
    public int TotalTokensUsed { get; init; } = 0;

    /// <summary>The execution strategy (e.g., "Fast", "DeepThought").</summary>
    [JsonPropertyName("execution_mode")]
    public required string ExecutionMode { get; init; }

    /// <summary>Maximum iterations allowed before forced termination.</summary>
    [JsonPropertyName("max_iterations")]
    public int MaxIterations { get; init; } = 3;
}