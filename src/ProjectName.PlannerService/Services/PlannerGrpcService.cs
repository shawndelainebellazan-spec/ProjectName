using Grpc.Core;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Logging;
using ProjectName.Contracts;
using ProjectName.Domain.ValueObjects; // The required domain object

namespace ProjectName.PlannerService.Services;

/// <summary>
/// I AM the gRPC Implementation for the Planner Agent. I map network requests to cognitive cycles.
/// </summary>
public class PlannerGrpcService : PlannerAgent.PlannerAgentBase
{
    private readonly AIAgent _agent;
    private readonly ILogger<PlannerGrpcService> _logger;

    public PlannerGrpcService(AIAgent agent, ILogger<PlannerGrpcService> logger)
    {
        _agent = agent;
        _logger = logger;
    }

    /// <summary>
    /// I process the goal and return the agent's strategic output.
    /// </summary>
    public override async Task<PlanResponse> GeneratePlan(PlanRequest request, ServerCallContext context)
    {
        // 1. Create Cognitive Frame from Seed Intent
        // This is the beginning of the structured thought process
        var frame = CognitiveFrame.FromSeed(request.Goal, Guid.NewGuid().ToString("N"));

        _logger.LogInformation("Agent {Name} is processing Frame {Id}", _agent.Name, frame.CycleId);

        try
        {
            // 2. Prepare the Prompt using the Frame's data
            var constraintsText = frame.WorkingMemory.ActiveConstraints.Any()
                ? string.Join(", ", frame.WorkingMemory.ActiveConstraints)
                : "none specified";

            var fullPrompt = $"Task: Decompose this goal into a step-by-step plan: {frame.WorkingMemory.CurrentGoal}. Constraints: {constraintsText}";

            // 3. Execute the Agent (Brain)
            var planOutput = await _agent.RunAsync(fullPrompt);

            // 4. Return the result
            return new PlanResponse
            {
                PlanJson = planOutput.Text,
                FeasibilityScore = 0.95,
                Rationale = $"Blueprint synthesized by {_agent.Name}"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Cognitive failure in Planner Agent.");
            throw new RpcException(new Status(StatusCode.Internal, ex.Message));
        }
    }
}