// Copyright (c) Tooensure LLC. All rights reserved.

using System.Collections.Generic;

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// I AM the Agent Manifest. I encapsulate the dynamic personality and operational logic of a Sovereign Agent.
/// </summary>
/// <remarks>
/// <para>
/// <strong>MY PURPOSE:</strong>
/// I serve as the "Cognitive Blueprint." I define who an agent is, what laws they must follow, 
/// and what tools (Hands) they are permitted to use.
/// </para>
/// <para>
/// <strong>ARCHITECTURE:</strong>
/// This record is designed for Mind-Body Separation. While the .NET substrate provides the "Body,"
/// I provide the "Mind" via serialized JSONB in the persistent ledger.
/// </para>
/// </remarks>
public sealed record AgentManifest
{
    /// <summary>
    /// I AM the Identity Mantra. 
    /// This is the self-grounding statement used to initialize the agent's context.
    /// </summary>
    /// <example>"I AM the Strategic Planner. I see complexity as a set of atomic tasks."</example>
    public string IdentityStatement { get; init; } = "I AM an uninitialized agent.";

    /// <summary>
    /// I AM the Core Directives.
    /// These are the non-negotiable prompt instructions that govern the agent's decision-making process.
    /// </summary>
    public string CoreDirectives { get; init; } = string.Empty;

    /// <summary>
    /// I AM the List of Constraints.
    /// These are the "North Face Stars" architectural and behavioral boundaries (e.g., "Always use Generic Repository").
    /// </summary>
    public List<string> Constraints { get; init; } = [];

    /// <summary>
    /// I AM the Tool Registry.
    /// This list contains the identifiers for MCP tools (The Agent's "Hands") that this identity is authorized to invoke.
    /// </summary>
    public List<string> RegisteredTools { get; init; } = [];

    /// <summary>
    /// I AM the Specialized Instincts.
    /// A dictionary of domain-specific knowledge or few-shot examples that prime the agent for specific tasks.
    /// </summary>
    public Dictionary<string, string> Instincts { get; init; } = [];
}