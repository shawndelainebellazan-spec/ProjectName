using System.Collections.Generic;

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// I AM the Dual Memory System. I define the working and long-term state of an Agent.
/// </summary>
/// <remarks>
/// This adheres to the CoALA-compliant dual memory architecture.
/// </remarks>
public record AgentMemory
{
    /// <summary>The fast, ephemeral memory for the current task context.</summary>
    public WorkingMemory Working { get; init; } = new()
    {
        CurrentGoal = string.Empty,
        ActiveConstraints = new List<string>(),
        AvailableTools = new List<string>(),
        IntermediateResults = new Dictionary<string, object>(),
        ContextState = new Dictionary<string, object>()
    };

    /// <summary>The persistent, queryable memory for past experiences and patterns.</summary>
    public LongTermMemory LongTerm { get; init; } = new();
}


/// <summary>
/// I AM the Long-Term Memory. I hold the learned wisdom (Patterns, Constraints).
/// </summary>
public record LongTermMemory
{
    /// <summary>Constraints learned from previous failures (Episodic Memory).</summary>
    public List<string> ConstraintHistory { get; init; } = new();

    /// <summary>Proven code templates/strategies (Procedural Memory).</summary>
    public List<string> SuccessTemplates { get; init; } = new();
}