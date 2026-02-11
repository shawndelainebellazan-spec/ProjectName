// Copyright (c) Microsoft. All rights reserved.

using ProjectName.Domain.Common;
using ProjectName.Domain.ValueObjects;

namespace ProjectName.Domain.Entities;

/// <summary>
/// I AM a Sovereign Agent identity. I represent a unique cognitive instance in the system.
/// </summary>
/// <remarks>
/// I bridge the gap between static C# execution (The Substrate) and dynamic AI thought (The Manifest).
/// </remarks>
public class Agent : BaseEntity
{
    /// <summary>
    /// Gets or sets the human-readable name of the agent.
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Gets or sets the semantic version of the agent's logic.
    /// </summary>
    public string Version { get; set; } = "1.0.0";

    /// <summary>
    /// Gets or sets the dynamic manifest (Identity, Directives, Constraints).
    /// Mapped to a JSONB column in the database.
    /// </summary>
    public AgentManifest Manifest { get; set; } = new();

    /// <summary>
    /// Gets or sets the status of the agent (Active, Hibernating, or Terminated).
    /// </summary>
    public string Status { get; set; } = "ACTIVE";
}