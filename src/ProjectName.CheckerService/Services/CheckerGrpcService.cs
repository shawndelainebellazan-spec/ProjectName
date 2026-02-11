// Copyright (c) Tooensure LLC. All rights reserved.

using Grpc.Core;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.Logging;
using ProjectName.Contracts;
using ProjectName.CheckerService.Workflows;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectName.CheckerService.Services;

/// <summary>
/// <strong>I AM the Checker gRPC Service.</strong>
/// <br/>
/// I am the Quality Mouth of the Staff agents. I bridge the gRPC substrate to the 
/// internal MAF Micro-Workflow that performs technical audits on Maker artifacts.
/// </summary>
/// <remarks>
/// <strong>MY MECHANICS:</strong>
/// I accept a Candidate Artifact and the Original Blueprint. I drive the 
/// <strong>AIAgent</strong> (The Auditor) through a verification loop to ensure 
/// zero architectural entropy. I speak the truth of the code.
/// </remarks>
public class CheckerGrpcService : CheckerAgent.CheckerAgentBase
{
    private readonly AIAgent _agent;
    private readonly ILogger<CheckerGrpcService> _logger;

    /// <summary>
    /// I initialize the service with the Sovereign Checker identity.
    /// </summary>
    /// <param name="agent">The agent identity injected via ServiceDefaults.</param>
    /// <param name="logger">The telemetry and logging provider.</param>
    public CheckerGrpcService(AIAgent agent, ILogger<CheckerGrpcService> logger)
    {
        _agent = agent;
        _logger = logger;
    }

    /// <summary>
    /// <strong>The Sovereign Audit.</strong>
    /// <br/>
    /// I accept an artifact for validation and return a structured technical verdict.
    /// </summary>
    public override async Task<CheckerResponse> ValidateArtifact(CheckerRequest request, ServerCallContext context)
    {
        _logger.LogInformation("ACTOR [Checker]: Starting audit for Trail: {TrailId}.", request.TrailId);

        try
        {
            // 1. WORKFLOW INITIALIZATION
            // I initialize the Checker's mind with the evidence: the artifact and the plan.
            Workflow workflow = CheckerMicroWorkflow.Create(_agent);
            var initialState = new CheckerState
            {
                ArtifactData = request.Artifact,
                OriginalPlanJson = request.OriginalPlanJson,
                TrailId = request.TrailId
            };

            // 2. EXECUTION (The Verification Loop)
            // I drive the audit workflow. The Checker uses its "Senses" (Roslyn analysis) 
            // to identify violations.
            await using Run run = await InProcessExecution.RunAsync(
                workflow,
                initialState,
                runId: Guid.NewGuid().ToString("N"),
                cancellationToken: context.CancellationToken);

            // 3. RESULT EXTRACTION
            // I extract the final CheckerState containing the structured verdict.
            var finalState = run.OutgoingEvents
                .OfType<WorkflowOutputEvent>()
                .LastOrDefault()?.Data as CheckerState;

            _logger.LogInformation("ACTOR [Checker]: Audit complete for Trail: {TrailId}. Result: {Status}",
                request.TrailId, finalState?.IsSchemaValid == true ? "VERDICT_READY" : "AUDIT_FAILURE");

            // 4. RESPONSE PACKAGING
            // I map the technical findings back to the gRPC response handles.
            return new CheckerResponse
            {
                IsPassed = finalState?.Status == "PASS",
                ReportJson = finalState?.FinalVerdictJson ?? "{}",
                Summary = finalState?.AuditSummary ?? "I have failed to produce a valid audit summary.",
                AuditConfidence = finalState?.AuditConfidence ?? 0.0
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ACTOR [Checker]: My audit logic has collapsed for Trail: {TrailId}.", request.TrailId);
            throw new RpcException(new Status(StatusCode.Internal, $"Checker Failure: {ex.Message}"));
        }
    }
}