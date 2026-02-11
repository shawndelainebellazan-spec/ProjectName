// Copyright (c) Tooensure LLC. All rights reserved.

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// <strong>I AM the Cognitive Frame.</strong> 
/// <br/>
/// I represent the discrete quantum of state passed between Sovereign Agents in the PMCR-O loop.
/// I am the single source of truth for the system's current state of consciousness at any given millisecond.
/// </summary>
/// <remarks>
/// <para>
/// <strong>PHILOSOPHY:</strong> 
/// In the Tooensure LLC architecture, Agents do not share mutable global state. Instead, they "inhabit" 
/// and modify me. I encapsulate the Context, Interpretation, Action, and Reflection of a specific execution cycle.
/// </para>
/// <para>
/// <strong>DATA PERSISTENCE:</strong>
/// I am designed to be serialized into a <strong>JSONB</strong> column within the PostgreSQL "Cognitive Trail" ledger.
/// This allows the system to reconstruct the exact "Thought Process" of an agent days or months after the event.
/// </para>
/// </remarks>
public sealed record CognitiveFrame
{
    /// <summary>
    /// I AM the unique identifier for this specific frame snapshot.
    /// I enable the "Lineage" of a thought to be tracked as it evolves through different agents.
    /// </summary>
    [JsonPropertyName("frame_id")]
    public required string FrameId { get; init; }

    /// <summary>
    /// I AM the Global Cycle ID. 
    /// I link this frame to a specific mission or request initiated by the Source (Human).
    /// </summary>
    [JsonPropertyName("cycle_id")]
    public required string CycleId { get; init; }

    /// <summary>
    /// I AM the Subjective Identity.
    /// I define the persona, role, and directives of the Agent currently processing this frame.
    /// </summary>
    [JsonPropertyName("identity")]
    public required AgentIdentity Identity { get; init; }

    /// <summary>
    /// I AM the Execution Context.
    /// I track the operational parameters of the loop, including the current phase (Plan, Make, Check, Reflect),
    /// the iteration count, and the remaining token/compute budget.
    /// </summary>
    [JsonPropertyName("context")]
    public required ExecutionContext Context { get; init; }

    /// <summary>
    /// I AM the Working Memory.
    /// I represent the Agent's "Short-Term" focus. I contain the immediate goal, 
    /// active architectural constraints, and the intermediate results (code, plans, logs) 
    /// produced by previous steps in the loop.
    /// </summary>
    [JsonPropertyName("working_memory")]
    public required WorkingMemory WorkingMemory { get; init; }

    /// <summary>
    /// I AM the Audit Metadata.
    /// I record the "Body" mechanics: timestamps of creation, the version of the frame schema,
    /// and searchable tags for indexing in the Cognitive Archive.
    /// </summary>
    [JsonPropertyName("metadata")]
    public required FrameMetadata Metadata { get; init; }

    /// <summary>
    /// <strong>The Genesis Factory.</strong> 
    /// I create a new CognitiveFrame from a raw Seed Intent provided by the Source.
    /// </summary>
    /// <param name="intent">The raw, potentially messy input from the Source (User).</param>
    /// <param name="cycleId">The unique correlation ID for this interaction loop.</param>
    /// <returns>A hydrated <see cref="CognitiveFrame"/> ready to be inhabited by the Strategic Planner.</returns>
    public static CognitiveFrame FromSeed(string intent, string cycleId)
        => new CognitiveFrame
        {
            FrameId = Guid.NewGuid().ToString("N"),
            CycleId = cycleId,

            Identity = new AgentIdentity
            {
                AgentName = "System.Orchestrator",
                AgentRole = "Conductor",
                AgentDomain = "Core",
                CoreDirective = "Initialize the PMCR-O Symphony.",
                IdentityStatement = "I AM the System. I bridge the Source and the Staff."
            },

            Context = new ExecutionContext
            {
                CurrentPhase = "INITIALIZATION",
                IterationNumber = 0,
                StartedAt = DateTimeOffset.UtcNow,
                TokenBudgetRemaining = 100000, // Default safety limit
                ExecutionMode = "Standard",
                MaxIterations = 5
            },

            WorkingMemory = new WorkingMemory
            {
                CurrentGoal = intent,
                ActiveConstraints = new List<string>(),
                AvailableTools = new List<string>(),
                IntermediateResults = new Dictionary<string, object>(),
                ContextState = new Dictionary<string, object>()
            },

            Metadata = new FrameMetadata
            {
                CreatedAt = DateTimeOffset.UtcNow,
                CreatedBy = "System",
                Version = "1.1.0",
                FrameType = "Seed",
                Tags = new List<string> { "seed", "initialization", "pmcro-v1" }
            }
        };
}