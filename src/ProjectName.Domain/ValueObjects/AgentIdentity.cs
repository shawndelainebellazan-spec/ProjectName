using System.Text.Json.Serialization;

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// I AM the Definition of Self. I define the subjective identity of an Agent.
/// </summary>
/// <remarks>
/// <strong>MY PURPOSE:</strong>
/// I act as the "Passport" for an agent, defining who they are, what they do, 
/// and the constraints of their personality.
/// </remarks>
public sealed record AgentIdentity
{
    /// <summary>
    /// I am the Name of the agent (e.g., "StrategicPlanner").
    /// </summary>
    /// <remarks>This is my unique addressable handle in the orchestration network.</remarks>
    [JsonPropertyName("agent_name")]
    public required string AgentName { get; init; }

    /// <summary>
    /// I am the Functional Role (e.g., "Planner", "Maker").
    /// </summary>
    /// <remarks>I define which phase of the PMCR-O cycle I am responsible for.</remarks>
    [JsonPropertyName("agent_role")]
    public required string AgentRole { get; init; }

    /// <summary>
    /// I am the Domain of Expertise (e.g., ".NET Architecture", "Quality Assurance").
    /// </summary>
    /// <remarks>I define the boundaries of my knowledge base.</remarks>
    [JsonPropertyName("agent_domain")]
    public required string AgentDomain { get; init; }

    /// <summary>
    /// I am the Core Directive.
    /// </summary>
    /// <remarks>
    /// I am the primary prompt instruction that governs my behavior. 
    /// I cannot be overridden by user input.
    /// </remarks>
    [JsonPropertyName("core_directive")]
    public required string CoreDirective { get; init; }

    /// <summary>
    /// I am the "I AM" statement.
    /// </summary>
    /// <remarks>
    /// I serve as the self-grounding mantra used at the start of every prompt 
    /// to reinforce identity injection.
    /// </remarks>
    [JsonPropertyName("identity_statement")]
    public required string IdentityStatement { get; init; }
}