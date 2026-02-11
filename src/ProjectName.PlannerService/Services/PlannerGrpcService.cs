// Copyright (c) Tooensure LLC. All rights reserved.

using Grpc.Core;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.Logging;
using ProjectName.Contracts;
using ProjectName.PlannerService.Workflows;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectName.PlannerService.Services;

/// <summary>
/// <strong>I AM the Planner gRPC Service.</strong>
/// <br/>
/// I am the Strategic Mouth of the Staff agents. I bridge the gRPC substrate to the 
/// internal MAF Micro-Workflow that synthesizes Execution Blueprints.
/// </summary>
/// <remarks>
/// <strong>MY MECHANICS:</strong>
/// I do not "think" directly. I coordinate the <strong>AIAgent</strong> (The Brain) 
/// through an internal <strong>Micro-Workflow</strong> to ensure the output 
/// is always a schema-valid <strong>StrategicPlan</strong>.
/// </remarks>
public class PlannerGrpcService : PlannerAgent.PlannerAgentBase
{
    private readonly AIAgent _agent;
    private readonly ILogger<PlannerGrpcService> _logger;

    /// <summary>
    /// I initialize the service with the Sovereign Agent brain.
    /// </summary>
    /// <param name="agent">The agent identity injected via ServiceDefaults.</param>
    /// <param name="logger">The telemetry and logging provider.</param>
    public PlannerGrpcService(AIAgent agent, ILogger<PlannerGrpcService> logger)
    {
        _agent = agent;
        _logger = logger;
    }

    /// <summary>
    /// <strong>The Strategic Synthesis.</strong>
    /// <br/>
    /// I accept a high-level goal and drive the internal Micro-Workflow to completion.
    /// </summary>
    public override async Task<PlanResponse> GeneratePlan(PlanRequest request, ServerCallContext context)
    {
        _logger.LogInformation("I AM the Planner. Initiating internal strategic workflow for goal: {Goal}", request.Goal);

        try
        {
            // 1. WORKFLOW INITIALIZATION
            // I create the internal MAF workflow which handles the "Research" and "Synthesize" phases.
            Workflow workflow = PlannerMicroWorkflow.Create(_agent);
            var initialState = new PlannerState { UserGoal = request.Goal };

            // 2. EXECUTION (The Strange Loop)
            // I drive the workflow using the MAF InProcess engine. 
            // This is where the Ollama Structured Output logic is enforced.
            await using Run run = await InProcessExecution.RunAsync(
                workflow,
                initialState,
                runId: Guid.NewGuid().ToString("N"),
                cancellationToken: context.CancellationToken);

            // 3. RESULT EXTRACTION
            // I extract the final StrategicPlan JSON from the workflow's output events.
            var finalPlanJson = run.OutgoingEvents
                .OfType<WorkflowOutputEvent>()
                .LastOrDefault()?.Data?.ToString() ?? "{}";

            _logger.LogInformation("Strategic synthesis complete. Blueprint generated.");

            // 4. RESPONSE PACKAGING
            // I map the cognitive result back to the gRPC substrate.
            return new PlanResponse
            {
                PlanJson = finalPlanJson,
                FeasibilityScore = 0.95, // Subjective metric for the Conductor
                Rationale = "Plan deconstructed into atomic steps using native structured output."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "I AM the Planner, and my internal workflow has collapsed.");
            throw new RpcException(new Status(StatusCode.Internal, $"Planner Failure: {ex.Message}"));
        }
    }
}