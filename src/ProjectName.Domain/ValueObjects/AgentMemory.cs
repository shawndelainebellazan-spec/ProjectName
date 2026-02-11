using System.Collections.Generic;

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// I AM the Dual Memory System. I define the working (short-term) and long-term state of an Agent.
/// </summary>
/// <remarks>
/// <strong>Architecture:</strong> This adheres to the CoALA (Cognitive Architectures for Language Agents) specification.
/// <br/>
/// It separates ephemeral task context from persistent procedural knowledge.
/// </remarks>
public record AgentMemory
{
    /// <summary>
    /// The fast, ephemeral memory for the current task context. 
    /// Reset after every cycle completion.
    /// </summary>
    public WorkingMemory Working { get; init; } = new()
    {
        CurrentGoal = string.Empty,
        ActiveConstraints = new List<string>(),
        AvailableTools = new List<string>(),
        IntermediateResults = new Dictionary<string, object>(),
        ContextState = new Dictionary<string, object>()
    };

    /// <summary>
    /// The persistent, queryable memory for past experiences, learned patterns, and successful templates.
    /// Populated by the <see cref="ReflectorService"/>.
    /// </summary>
    public LongTermMemory LongTerm { get; init; } = new();
}

/// <summary>
/// Represents the ephemeral Working Memory used during the active task.
/// </summary>
public sealed record WorkingMemory
{
    /// <summary>The immediate objective of the current step.</summary>
    public required string CurrentGoal { get; init; }

    /// <summary>
    /// Active architectural or logical constraints to adhere to (e.g., "Must use FileSystem MCP").
    /// </summary>
    public required List<string> ActiveConstraints { get; init; }

    /// <summary>List of MCP tools currently available to the agent for this specific task.</summary>
    public required List<string> AvailableTools { get; init; }

    /// <summary>Key-value store of outputs from previous steps (e.g., Plans, Code, Logs).</summary>
    public required Dictionary<string, object> IntermediateResults { get; init; }

    /// <summary>Arbitrary context state for plugin/extension usage.</summary>
    public required Dictionary<string, object> ContextState { get; init; }
}

/// <summary>
/// Represents the Long-Term Memory (Episodic and Procedural).
/// </summary>
public record LongTermMemory
{
    /// <summary>
    /// Constraints learned from previous failures (Episodic Memory).
    /// Used to prevent repeating the same errors in future cycles.
    /// </summary>
    public List<string> ConstraintHistory { get; init; } = new();

    /// <summary>
    /// Proven code templates and strategies that have resulted in SUCCESS (Procedural Memory).
    /// </summary>
    public List<string> SuccessTemplates { get; init; } = new();
}