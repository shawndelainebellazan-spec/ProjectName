// Copyright (c) Tooensure LLC. All rights reserved.

using System;
using System.Collections.Generic;
using ProjectName.Domain.Common;

namespace ProjectName.Domain.Entities;

/// <summary>
/// <strong>I AM the Cognitive Trail.</strong> 
/// <br/>
/// I represent the persistent Ledger of Intent and Action for a single mission.
/// I am the "Historical Consciousness" of the Sovereign Agent system.
/// </summary>
/// <remarks>
/// <para>
/// <strong>MY PURPOSE:</strong>
/// My role is to bridge the gap between ephemeral AI thoughts and permanent organizational wisdom. 
/// I store the cumulative results of the <strong>PMCR-O</strong> (Plan-Make-Check-Reflect) loop.
/// </para>
/// <para>
/// <strong>THE PROPRIETARY MOAT:</strong>
/// By recording not just the code produced, but the <i>reasoning</i> (Reflection) and 
/// the <i>failures</i> (Check Verdicts), I allow Tooensure LLC to refine its "Locked Thoughts" 
/// and improve Agent performance over time.
/// </para>
/// </remarks>
public class CognitiveTrail : BaseEntity
{
    /// <summary>
    /// I AM the Initial Intent. 
    /// This is the raw "Seed" provided by the Source (Human) that ignited this mission.
    /// </summary>
    public string InitialIntent { get; set; } = string.Empty;

    /// <summary>
    /// I AM the Chronological Cycles.
    /// This collection represents the iterative evolution of the mission. Each record captures 
    /// a discrete "Strange Loop" through the PMCR-O phases.
    /// </summary>
    /// <remarks>
    /// This property is mapped to a <strong>JSONB</strong> column in PostgreSQL.
    /// </remarks>
    public List<CycleRecord> Cycles { get; set; } = new();

    /// <summary>
    /// I AM the Temporal Anchor. 
    /// I record the exact moment (UTC) the mission was initialized.
    /// </summary>
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// I AM the Moment of Completion.
    /// If null, the mission is still active in the substrate.
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// I AM the Mission Status. 
    /// Valid states include: INITIALIZING, IN_PROGRESS, AWAITING_APPROVAL, COMPLETED, FAILED.
    /// </summary>
    public string Status { get; set; } = "INITIALIZING";

    /// <summary>
    /// I AM the Total Computed Duration.
    /// I track the cumulative time spent across all staff agents for this mission.
    /// </summary>
    public TimeSpan TotalProcessingTime => CompletedAt.HasValue
        ? CompletedAt.Value - StartedAt
        : DateTime.UtcNow - StartedAt;
}

/// <summary>
/// <strong>I AM the Cycle Record.</strong>
/// <br/>
/// I encapsulate the structured data produced within a single iteration of the PMCR-O loop.
/// </summary>
public record CycleRecord
{
    /// <summary>The iteration count (e.g., Cycle #1, Cycle #2).</summary>
    public int IterationNumber { get; init; }

    /// <summary>The blueprint produced by the Planner Agent.</summary>
    public string PlanJson { get; init; } = "{}";

    /// <summary>The artifacts (code/text) produced by the Maker Agent.</summary>
    public string ResultJson { get; init; } = "{}";

    /// <summary>The technical audit produced by the Checker Agent.</summary>
    public string VerdictJson { get; init; } = "{}";

    /// <summary>The architectural wisdom and next-steps produced by the Reflector Agent.</summary>
    public string ReflectionJson { get; init; } = "{}";

    /// <summary>Duration of this specific cycle in milliseconds.</summary>
    public long DurationMs { get; init; }

    /// <summary>Timestamp of the cycle's snapshot.</summary>
    public DateTime CapturedAt { get; init; } = DateTime.UtcNow;
}