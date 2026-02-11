// Copyright (c) Tooensure LLC. All rights reserved.

using Grpc.Core;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.Logging;
using ProjectName.Contracts;
using ProjectName.ReflectorService.Workflows;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ProjectName.ReflectorService.Services;

/// <summary>
/// <strong>I AM the Reflector gRPC Service.</strong>
/// <br/>
/// I am the Metabolic Mouth of the Staff agents. I bridge the gRPC substrate to the 
/// internal MAF Micro-Workflow that extracts architectural wisdom from failure and success.
/// </summary>
/// <remarks>
/// <strong>MY MECHANICS:</strong>
/// I do not merely report errors; I perform <strong>Root Cause Analysis</strong>. 
/// I drive the <strong>AIAgent</strong> (The Analyst) to compare intent vs. reality, 
/// producing the "Enhanced Constraints" that form the proprietary moat of Tooensure LLC.
/// </remarks>
public class ReflectorGrpcService : ReflectorAgent.ReflectorAgentBase
{
    private readonly AIAgent _agent;
    private readonly ILogger<ReflectorGrpcService> _logger;

    /// <summary>
    /// I initialize the service with the Sovereign Reflector identity.
    /// </summary>
    /// <param name="agent">The agent identity injected via ServiceDefaults.</param>
    /// <param name="logger">The telemetry and logging provider.</param>
    public ReflectorGrpcService(AIAgent agent, ILogger<ReflectorGrpcService> logger)
    {
        _agent = agent;
        _logger = logger;
    }

    /// <summary>
    /// <strong>The Sovereign Reflection.</strong>
    /// <br/>
    /// I analyze a completed cycle and return structured insights and a recommended path forward.
    /// </summary>
    public override async Task<ReflectorResponse> Reflect(ReflectorRequest request, ServerCallContext context)
    {
        _logger.LogInformation("ACTOR [Reflector]: Starting metabolic analysis for Trail: {TrailId}.", request.TrailId);

        try
        {
            // 1. WORKFLOW INITIALIZATION
            // I initialize the Reflector's mind with the full cycle context.
            Workflow workflow = ReflectorMicroWorkflow.Create(_agent);
            var initialState = new ReflectorState
            {
                TrailId = request.TrailId,
                OriginalPlan = request.Plan,
                ExecutionResult = request.Result,
                ValidationReport = request.Validation
            };

            // 2. EXECUTION (The Analytical Loop)
            // I drive the reflection workflow. The Reflector uses the Ollama Brain 
            // to synthesize wisdom from the raw data.
            await using Run run = await InProcessExecution.RunAsync(
                workflow,
                initialState,
                runId: Guid.NewGuid().ToString("N"),
                cancellationToken: context.CancellationToken);

            // 3. RESULT EXTRACTION
            // I extract the final ReflectorState containing the wisdom and recommendations.
            var finalState = run.OutgoingEvents
                .OfType<WorkflowOutputEvent>()
                .LastOrDefault()?.Data as ReflectorState;

            _logger.LogInformation("ACTOR [Reflector]: Reflection complete for Trail: {TrailId}. Recommended: {Action}",
                request.TrailId, finalState?.RecommendedAction ?? "UNKNOWN");

            // 4. RESPONSE PACKAGING
            // I map the metabolic findings back to the gRPC response handles.
            return new ReflectorResponse
            {
                InsightsJson = finalState?.FinalInsightsJson ?? "{}",
                RecommendedAction = finalState?.RecommendedAction ?? "ITERATE",
                Summary = finalState?.ReflectionSummary ?? "I have failed to extract meaningful wisdom from this cycle."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ACTOR [Reflector]: My reflection logic has collapsed for Trail: {TrailId}.", request.TrailId);
            throw new RpcException(new Status(StatusCode.Internal, $"Reflector Failure: {ex.Message}"));
        }
    }
}