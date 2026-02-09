using Grpc.Core;
using Microsoft.AspNetCore.Mvc;
using ProjectName.Contracts;
using Swashbuckle.AspNetCore.Annotations;
using System.Net.Mime;

namespace ProjectName.OrchestratorApi.Controllers;

/// <summary>
/// Orchestration gateway for the Strategic Planner Agent.
/// </summary>
/// <remarks>
/// This controller bridges public RESTful requests to the internal gRPC-based 
/// Planner service, initiating the first phase of the PMCR-O cognitive cycle.
/// </remarks>
[ApiController]
[Route("api/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class PlannerController : ControllerBase
{
    private readonly PlannerAgent.PlannerAgentClient _plannerClient;
    private readonly ILogger<PlannerController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="PlannerController"/>.
    /// </summary>
    /// <param name="plannerClient">The gRPC client for the internal Planner service.</param>
    /// <param name="logger">Telemetry and logging provider.</param>
    public PlannerController(PlannerAgent.PlannerAgentClient plannerClient, ILogger<PlannerController> logger)
    {
        _plannerClient = plannerClient;
        _logger = logger;
    }

    /// <summary>
    /// Triggers the Strategic Planner to generate an execution blueprint.
    /// </summary>
    /// <param name="request">The goal and constraints for the Agent.</param>
    /// <returns>A structured JSON plan and feasibility assessment.</returns>
    /// <response code="200">Returns the generated strategic plan.</response>
    /// <response code="400">If the intent is null or empty.</response>
    /// <response code="503">If the internal Agent service is unavailable.</response>
    [HttpPost("generate")]
    [SwaggerOperation(
        Summary = "Initiates Strategic Planning",
        Description = "Sends a high-level goal to the Planner Agent. The agent deconstructs the goal into atomic, verifiable steps.",
        OperationId = "GenerateStrategicPlan",
        Tags = new[] { "Cognitive Cycle - Phase 1" }
    )]
    [SwaggerResponse(200, "The plan was successfully generated.", typeof(PlanResultDto))]
    [SwaggerResponse(400, "Invalid input data.")]
    [SwaggerResponse(503, "The Planner Agent brain is currently unreachable.")]
    public async Task<IActionResult> GeneratePlan([FromBody] PlanRequestDto request)
    {
        if (string.IsNullOrWhiteSpace(request.Goal))
        {
            return BadRequest("A Goal (User Intent) is required to initiate planning.");
        }

        _logger.LogInformation("REST Request: Initiating plan for Goal: {Goal}", request.Goal);

        try
        {
            // Map REST DTO to gRPC Message
            var grpcRequest = new PlanRequest
            {
                Goal = request.Goal
            };

            if (request.Constraints != null)
                grpcRequest.Constraints.AddRange(request.Constraints);

            if (request.PreviousFailures != null)
                grpcRequest.PreviousFailures.AddRange(request.PreviousFailures);

            // Execute Internal gRPC Call
            var response = await _plannerClient.GeneratePlanAsync(grpcRequest);

            // Map gRPC Response back to REST DTO
            return Ok(new PlanResultDto
            {
                PlanJson = response.PlanJson,
                FeasibilityScore = response.FeasibilityScore,
                Rationale = response.Rationale,
                AgentIdentity = "StrategicPlanner_v1"
            });
        }
        catch (RpcException ex)
        {
            _logger.LogError(ex, "gRPC error during planning phase.");
            return StatusCode(503, new { Error = "Agent Communication Failure", Details = ex.Status.Detail });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in Orchestrator API.");
            return StatusCode(500, new { Error = "Critical System Error", Message = ex.Message });
        }
    }
}

#region Models

/// <summary>
/// Data Transfer Object for initiating a planning request.
/// </summary>
public class PlanRequestDto
{
    /// <summary>
    /// The high-level objective the user wants to achieve.
    /// </summary>
    /// <example>Build a secure authentication service using .NET 10.</example>
    public string Goal { get; set; } = string.Empty;

    /// <summary>
    /// Optional hard constraints (rules) the Planner must follow.
    /// </summary>
    /// <example>["Use PostgreSQL", "Strict Clean Architecture"]</example>
    public List<string>? Constraints { get; set; }

    /// <summary>
    /// Feedback from previous iterations to help the Planner self-correct.
    /// </summary>
    public List<string>? PreviousFailures { get; set; }
}

/// <summary>
/// Represents the result of a successful planning cycle.
/// </summary>
public class PlanResultDto
{
    /// <summary>
    /// The raw JSON structure representing the steps of the plan.
    /// </summary>
    public string PlanJson { get; set; } = string.Empty;

    /// <summary>
    /// The Agent's confidence in achieving the goal (0.0 to 1.0).
    /// </summary>
    public double FeasibilityScore { get; set; }

    /// <summary>
    /// The reasoning behind the chosen plan steps.
    /// </summary>
    public string Rationale { get; set; } = string.Empty;

    /// <summary>
    /// The name of the specific Agent that generated this plan.
    /// </summary>
    public string AgentIdentity { get; set; } = string.Empty;
}

#endregion