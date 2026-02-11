// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.1.0
// MISSION: Maintaining Temporal Continuity for Active Missions
// STATUS: HIGH_FIDELITY_MEMORY_CONTROLLER

using System;
using System.Collections.Concurrent;
using Microsoft.Agents.AI.Workflows;

namespace ProjectName.OrchestratorApi.Workflows;

/// <summary>
/// <strong>I AM the Workflow Registry.</strong>
/// <br/>
/// I act as the volatile memory of the Conductor's nervous system. I maintain the 
/// live execution handles for missions that are currently inhabiting the substrate.
/// </summary>
/// <remarks>
/// <para>
/// <strong>MY MISSION:</strong>
/// I bridge the temporal gap in Human-in-the-Loop cycles. When a mission pauses at the 
/// <strong>Human_Approval_Gate</strong>, I hold its state so that it can be resumed 
/// exactly where it left off once the Source provides a decision.
/// </para>
/// <para>
/// <strong>ARCHITECTURE:</strong>
/// I utilize a <strong>ConcurrentDictionary</strong> to ensure thread-safe access to 
/// active missions in high-concurrency industrial environments.
/// </para>
/// </remarks>
public class WorkflowRegistry
{
    private readonly ConcurrentDictionary<Guid, Run> _activeRuns = new();

    /// <summary>
    /// <strong>Cognitive Registration.</strong>
    /// <br/>
    /// I take ownership of a live workflow run and link it to its persistent Trail ID.
    /// </summary>
    /// <param name="trailId">The unique GUID of the mission ledger.</param>
    /// <param name="run">The active MAF execution handle.</param>
    public void Register(Guid trailId, Run run)
    {
        // I anchor the run handle to the Trail ID.
        // This allows the OrchestrationController to find this specific 'thought' later.
        _activeRuns[trailId] = run;
    }

    /// <summary>
    /// <strong>Consciousness Retrieval.</strong>
    /// <br/>
    /// I attempt to locate a live run so the Conductor can resume or query it.
    /// </summary>
    /// <param name="trailId">The unique identifier of the mission.</param>
    /// <param name="run">The retrieved run handle, or null if not found.</param>
    /// <returns>True if the mission is currently alive in memory.</returns>
    public bool TryGetRun(Guid trailId, out Run? run)
    {
        return _activeRuns.TryGetValue(trailId, out run);
    }

    /// <summary>
    /// <strong>Memory Purge.</strong>
    /// <br/>
    /// I release the handle for a mission once it has reached a terminal state (Completed or Failed).
    /// </summary>
    /// <param name="trailId">The identifier of the mission to remove.</param>
    public void Remove(Guid trailId)
    {
        // I ensure the substrate does not leak memory by purging finished missions.
        _activeRuns.TryRemove(trailId, out _);
    }

    /// <summary>
    /// <strong>System Audit.</strong>
    /// <br/>
    /// I provide the count of missions currently inhabiting the substrate.
    /// </summary>
    public int ActiveMissionCount => _activeRuns.Count;
}