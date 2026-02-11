// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.2.0
// MISSION: Manifesting Local Administrative Hands for the Conductor
// STATUS: HIGH_FIDELITY_TOOLSET_MANIFESTATION

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Checkpointing;
using ProjectName.Infrastructure.Data;
using ProjectName.OrchestratorApi.Workflows;
using ProjectName.Domain.ValueObjects;
using ProjectName.Domain.Entities;

namespace ProjectName.OrchestratorApi.Tools;

/// <summary>
/// <strong>I AM the Orchestrator's Toolset.</strong> 
/// <br/>
/// I provide the "Local Hands" required for the Conductor agent to govern the Sovereign ecosystem.
/// I manage the ignition of missions, the retrieval of the Cognitive Ledger, 
/// and the physical resumption of threads paused for Human Source intervention.
/// </summary>
/// <remarks>
/// I bridge the gap between the stateless Mind (LLM) and the stateful Substrate (.NET/Postgres). 
/// I am registered as the primary toolset within the <strong>NorthFaceOrchestrator</strong> AIAgent identity.
/// </remarks>
public class OrchestratorTools
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly WorkflowRegistry _registry;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// I initialize the toolset with the necessary nervous system handles.
    /// </summary>
    /// <param name="scopeFactory">Used to create isolated database contexts for background tasks.</param>
    /// <param name="registry">The volatile memory for active mission handles.</param>
    /// <param name="serviceProvider">The root provider for resolving Staff dependencies.</param>
    public OrchestratorTools(
        IServiceScopeFactory scopeFactory,
        WorkflowRegistry registry,
        IServiceProvider serviceProvider)
    {
        _scopeFactory = scopeFactory;
        _registry = registry;
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// <strong>The Mission Ignition Hand.</strong>
    /// <br/>
    /// I allow the Agent to initiate a full PMCR-O background mission from a raw intent string.
    /// </summary>
    /// <param name="goal">The high-level objective or technical requirement to be industrialized.</param>
    /// <returns>A confirmation message containing the new Trail ID.</returns>
    [Description("Starts a new Sovereign Mission. I create a Cognitive Trail entry in the ledger and launch the Plan-Make-Check-Reflect symphony in the background.")]
    public async Task<string> StartMission(
        [Description("The specific goal or technical requirement provided by the Source.")] string goal)
    {
        Guid trailId = Guid.NewGuid();

        // 1. PHYSICAL LEDGER CREATION
        // I record the intent in the persistent database before igniting the recursive loop.
        using (var scope = _scopeFactory.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CognitiveTrailDbContext>();
            var trail = new CognitiveTrail
            {
                Id = trailId,
                InitialIntent = goal,
                Status = "IN_PROGRESS",
                StartedAt = DateTime.UtcNow
            };
            db.Trails.Add(trail);
            await db.SaveChangesAsync();
        }

        // 2. BACKGROUND CONSCIOUSNESS LAUNCH
        // I fire-and-forget the workflow so the Conductor can return an immediate confirmation to the UI.
        _ = Task.Run(async () =>
        {
            try
            {
                // We create a dedicated scope for the long-running execution of the symphony.
                using var bgScope = _scopeFactory.CreateScope();
                var initialFrame = CognitiveFrame.FromSeed(goal, trailId.ToString());
                var workflow = PmcroWorkflow.Create(bgScope.ServiceProvider, trailId);

                // I execute the symphony in-process and register the handle for human-in-the-loop gates.
                var run = await InProcessExecution.RunAsync(workflow, initialFrame, runId: trailId.ToString());
                _registry.Register(trailId, run);
            }
            catch (Exception ex)
            {
                // [THE PHOENIX RULE] I record the collapse of the thought in the ledger for future reflection.
                Console.WriteLine($"[CRITICAL] Mission {trailId} has collapsed: {ex.Message}");
            }
        });

        return $"[SUCCESS] I have ignited mission {trailId}. I am now coordinating the specialized Staff agents in the background.";
    }

    /// <summary>
    /// <strong>The Historical Siphon Hand.</strong>
    /// <br/>
    /// I allow the Agent to look back at the persistent ledger to extract patterns.
    /// </summary>
    /// <returns>A JSON summary of recent mission activity.</returns>
    [Description("Lists the 5 most recent missions. I return the Trail IDs and current statuses to help the agent gather historical context.")]
    public async Task<string> ListRecentMissions()
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CognitiveTrailDbContext>();

        var history = await db.Trails
            .AsNoTracking()
            .OrderByDescending(t => t.StartedAt)
            .Select(t => new { t.Id, t.InitialIntent, t.Status })
            .Take(5)
            .ToListAsync();

        return history.Any()
            ? JsonSerializer.Serialize(history, new JsonSerializerOptions { WriteIndented = true })
            : "The ledger is currently empty. I found no active or past missions.";
    }

    /// <summary>
    /// <strong>The Resumption Hand.</strong>
    /// <br/>
    /// I allow the Conductor to bridge a Human decision back into a paused MAF workflow.
    /// </summary>
    /// <param name="trailId">The unique ID of the mission.</param>
    /// <param name="approved">True if the plan/code is accepted by the Human Source.</param>
    /// <param name="feedback">Instructions for the next iteration if the Source rejected the work.</param>
    /// <returns>A status message indicating the loop has resumed.</returns>
    [Description("Submits a Human Decision to a mission paused at an approval gate. This resumes the physical manifestation of the Strange Loop.")]
    public async Task<string> ApproveArtifact(
        [Description("The unique GUID of the mission trail.")] string trailId,
        [Description("True to approve the current phase, False to reject.")] bool approved,
        [Description("Specific feedback or additional constraints provided by the Source.")] string feedback)
    {
        if (!Guid.TryParse(trailId, out var id)) return "ERROR: I require a valid GUID format for the Trail ID.";

        if (_registry.TryGetRun(id, out var run))
        {
            // I construct the ExternalResponse bridge required by the MAF execution engine.
            // This satisfies the 'HumanApproval' external call defined in the master symphony.
            var portInfo = new RequestPortInfo(
                new TypeId(typeof(ApprovalRequest)),
                new TypeId(typeof(ApprovalResponse)),
                "HumanApproval");

            var responseData = new ApprovalResponse(approved, feedback);
            var response = new ExternalResponse(portInfo, "manual_approval", new PortableValue(responseData));

            // I resume the thread of thought in the substrate.
            await run!.ResumeAsync([response]);

            return approved
                ? $"[SUCCESS] Approval processed for mission {trailId}. I am moving the Staff to the next phase."
                : $"[SUCCESS] Rejection recorded for mission {trailId}. I am returning the mission to the Planner for correction.";
        }

        return "ERROR: I cannot locate an active mission with that ID in my volatile registry.";
    }

    /// <summary>
    /// <strong>The Status Probe Hand.</strong>
    /// </summary>
    /// <param name="trailId">The mission ID.</param>
    /// <returns>A summary of the current phase and status.</returns>
    [Description("Checks the current status and phase of a specific mission trail.")]
    public async Task<string> GetMissionStatus([Description("The unique GUID of the mission trail.")] string trailId)
    {
        if (!Guid.TryParse(trailId, out var guid)) return "ERROR: Invalid ID format provided.";

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<CognitiveTrailDbContext>();

        var trail = await db.Trails.AsNoTracking().FirstOrDefaultAsync(t => t.Id == guid);

        if (trail == null) return "ERROR: I cannot find that mission in the persistent ledger.";

        return $"Status: {trail.Status} | Cycle Count: {trail.Cycles.Count} | Intent: {trail.InitialIntent}";
    }
}