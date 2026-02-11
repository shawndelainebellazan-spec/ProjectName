// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.3.0
// MISSION: Interfacing Human Intent with Sovereign Execution
// STATUS: HIGH_FIDELITY_CONTROLLER_MANIFESTATION

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Checkpointing;
using ProjectName.Infrastructure.Data;
using ProjectName.Domain.Entities;
using ProjectName.Domain.ValueObjects;
using ProjectName.OrchestratorApi.Workflows;
using Swashbuckle.AspNetCore.Annotations;

namespace ProjectName.OrchestratorApi.Controllers;

/// <summary>
/// <strong>I AM the Orchestration Controller.</strong> 
/// <br/>
/// I am the physical gateway through which Human Intent enters the Sovereign Agent ecosystem. 
/// I ignite missions, report on the evolution of thoughts, and facilitate the 
/// <strong>Human-in-the-Loop</strong> gates.
/// </summary>
/// <remarks>
/// <strong>MY ARCHITECTURAL DUTIES:</strong>
/// 1. <strong>IGNITION:</strong> I transform raw text into a persistent <see cref="CognitiveTrail"/>.
/// 2. <strong>REGISTRATION:</strong> I anchor live MAF <see cref="Run"/> handles to the registry.
/// 3. <strong>SOVEREIGNTY:</strong> I provide the mechanism for the Source to approve or reject plans.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
public class OrchestrationController : ControllerBase
{
    private readonly CognitiveTrailDbContext _db;
    private readonly WorkflowRegistry _registry;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<OrchestrationController> _logger;

    /// <summary>
    /// I initialize the gateway with the necessary infrastructure handles.
    /// </summary>
    /// <param name="db">The persistent memory substrate (PostgreSQL).</param>
    /// <param name="registry">The short-term memory of active execution handles.</param>
    /// <param name="serviceProvider">The service resolver for staff project dependencies.</param>
    /// <param name="logger">The telemetry and audit provider.</param>
    public OrchestrationController(
        CognitiveTrailDbContext db,
        WorkflowRegistry registry,
        IServiceProvider serviceProvider,
        ILogger<OrchestrationController> logger)
    {
        _db = db;
        _registry = registry;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    /// <summary>
    /// <strong>Mission Ignition.</strong>
    /// <br/>
    /// I accept a high-level goal and launch the PMCR-O symphony in the background.
    /// </summary>
    /// <param name="goal">The high-level intent provided by the Source.</param>
    /// <returns>A confirmation of ignition and the unique Trail ID.</returns>
    [HttpPost("missions")]
    [SwaggerOperation(
        Summary = "Ignite Sovereign Mission",
        Description = "Creates a new Cognitive Trail and starts the background orchestration loop."
    )]
    public async Task<IActionResult> StartMission([FromBody] string goal)
    {
        var trailId = Guid.NewGuid();
        _logger.LogInformation("I AM igniting mission: {TrailId}. Goal: {Goal}", trailId, goal);

        try
        {
            // 1. PHYSICAL LEDGER ENTRY
            // I ground the mission in the persistent memory before execution begins.
            var trail = new CognitiveTrail
            {
                Id = trailId,
                InitialIntent = goal,
                Status = "IN_PROGRESS",
                StartedAt = DateTime.UtcNow
            };
            _db.Trails.Add(trail);
            await _db.SaveChangesAsync();

            // 2. CONSCIOUSNESS LAUNCH
            // I fire-and-forget the workflow into the MAF engine.
            // I use Task.Run to ensure the HTTP request returns an immediate ACK.
            _ = Task.Run(async () =>
            {
                try
                {
                    // I generate the initial quantum of state.
                    var initialFrame = CognitiveFrame.FromSeed(goal, trailId.ToString());

                    // I manifest the PMCR-O Symphony workflow.
                    var workflow = PmcroWorkflow.Create(_serviceProvider, trailId);

                    // I execute the workflow in-process.
                    var run = await InProcessExecution.RunAsync(
                        workflow,
                        initialFrame,
                        runId: trailId.ToString());

                    // I register the handle. This is CRITICAL for Human-in-the-Loop resumption.
                    _registry.Register(trailId, run);
                }
                catch (Exception ex)
                {
                    _logger.LogCritical(ex, "The symphony for mission {TrailId} has collapsed.", trailId);
                }
            });

            return AcceptedAtAction(nameof(GetTrail), new { id = trailId }, new { TrailId = trailId, Message = "Mission ignited successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "I failed to manifest the ledger for mission {TrailId}.", trailId);
            return StatusCode(500, "Ledger manifestation failure.");
        }
    }

    /// <summary>
    /// <strong>Source Decision Manifestation.</strong>
    /// <br/>
    /// I submit an approval or rejection back to a paused mission.
    /// </summary>
    /// <param name="id">The Guid of the mission trail.</param>
    /// <param name="decision">The Human verdict and optional feedback.</param>
    /// <returns>A confirmation that the loop has resumed.</returns>
    [HttpPost("missions/{id}/approve")]
    [SwaggerOperation(
        Summary = "Submit Sovereign Decision",
        Description = "Resumes a paused mission by providing the required human validation."
    )]
    public async Task<IActionResult> ApproveArtifact(Guid id, [FromBody] ApprovalResponse decision)
    {
        // I attempt to retrieve the live run handle from the registry.
        if (_registry.TryGetRun(id, out var run))
        {
            _logger.LogInformation("I AM submitting a Source Decision for mission: {TrailId}. Approved: {IsApproved}", id, decision.IsApproved);

            // I construct the ExternalResponse required to bridge the REST-to-Workflow boundary.
            // This satisfies the 'HumanApproval' external call defined in the PmcroWorkflow.
            var portInfo = new RequestPortInfo(
                new TypeId(typeof(ApprovalRequest)),
                new TypeId(typeof(ApprovalResponse)),
                "HumanApproval");

            var responsePayload = new ExternalResponse(portInfo, "manual_approval", new PortableValue(decision));

            // I resume the workflow. The staff will move to the next phase (Make) or return (Plan).
            await run!.ResumeAsync([responsePayload]);

            return Ok(new { Message = "Decision processed. Strange Loop resuming." });
        }

        return NotFound($"No active mission with ID {id} found in the registry.");
    }

    /// <summary>
    /// <strong>Cognitive Ledger Inspection.</strong>
    /// <br/>
    /// I retrieve the full historical record of thoughts for a mission.
    /// </summary>
    /// <param name="id">The Guid of the mission trail.</param>
    /// <returns>The Cognitive Trail entity including all cycle records.</returns>
    [HttpGet("missions/{id}")]
    [SwaggerOperation(Summary = "Inspect Cognitive Trail", Description = "Retrieves the full historical ledger of intent, plans, audits, and reflections.")]
    public async Task<IActionResult> GetTrail(Guid id)
    {
        var trail = await _db.Trails
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trail == null) return NotFound();

        return Ok(trail);
    }
}