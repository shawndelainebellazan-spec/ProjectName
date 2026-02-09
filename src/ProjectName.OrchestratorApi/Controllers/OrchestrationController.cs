// ==============================================================================
// CYCLE_ID: PMCRO-BUILD-FIX-20260207
// PURPOSE: Orchestration Controller - Implements the PMCR "Strange Loop"
// COPYRIGHT: Tooensure LLC - Proprietary and Confidential
// ==============================================================================
using Microsoft.AspNetCore.Mvc;
using ProjectName.Contracts;
using System.Text.Json;

namespace ProjectName.OrchestratorApi.Controllers
{
    /// <summary>
    /// I AM the Orchestration Controller. I conduct the PMCR-O symphony.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class OrchestrationController : ControllerBase
    {
        private readonly PlannerAgent.PlannerAgentClient _planner;
        private readonly MakerAgent.MakerAgentClient _maker;
        private readonly CheckerAgent.CheckerAgentClient _checker;
        private readonly ReflectorAgent.ReflectorAgentClient _reflector;
        private readonly ILogger<OrchestrationController> _logger;

        private const int MaxIterations = 3;

        public OrchestrationController(
            PlannerAgent.PlannerAgentClient planner,
            MakerAgent.MakerAgentClient maker,
            CheckerAgent.CheckerAgentClient checker,
            ReflectorAgent.ReflectorAgentClient reflector,
            ILogger<OrchestrationController> logger)
        {
            _planner = planner;
            _maker = maker;
            _checker = checker;
            _reflector = reflector;
            _logger = logger;
        }

        /// <summary>
        /// Executes a complete PMCR-O cycle with the "Strange Loop" mechanism.
        /// </summary>
        /// <param name="request">The execution request containing the goal</param>
        /// <returns>The complete cycle result including all iterations</returns>
        [HttpPost("execute")]
        public async Task<IActionResult> ExecuteCycle([FromBody] ExecutionRequest request)
        {
            try
            {
                _logger.LogInformation("🎭 I AM the Orchestrator. Beginning PMCR-O Cycle for goal: {Goal}",
                    request.Goal);

                var cycleId = $"CYCLE-{DateTimeOffset.UtcNow:yyyyMMdd-HHmmss}";
                var iterations = new List<IterationResult>();
                var currentConstraints = new List<string>(request.InitialConstraints ?? new List<string>());

                for (int iteration = 1; iteration <= MaxIterations; iteration++)
                {
                    _logger.LogInformation("🔄 Starting Iteration {Iteration}/{Max}", iteration, MaxIterations);

                    var iterationResult = await ExecuteIteration(
                        cycleId,
                        iteration,
                        request.Goal,
                        currentConstraints);

                    iterations.Add(iterationResult);

                    // Check if we should continue or stop
                    var decision = DetermineNextAction(iterationResult);

                    _logger.LogInformation("📊 Iteration {Iteration} Status: {Status}, Decision: {Decision}",
                        iteration, iterationResult.ValidationStatus, decision);

                    if (decision == "ACCEPT" || decision == "COMPLETE")
                    {
                        _logger.LogInformation("✅ Cycle completed successfully after {Iteration} iteration(s)",
                            iteration);

                        return Ok(new CycleResult
                        {
                            CycleId = cycleId,
                            Status = "COMPLETED",
                            FinalDecision = decision,
                            TotalIterations = iteration,
                            Iterations = iterations,
                            FinalArtifact = iterationResult.Artifact,
                            CompletedAt = DateTimeOffset.UtcNow
                        });
                    }

                    if (decision == "PIVOT")
                    {
                        _logger.LogWarning("🔀 Pivot recommended. This would require user intervention.");

                        return Ok(new CycleResult
                        {
                            CycleId = cycleId,
                            Status = "REQUIRES_PIVOT",
                            FinalDecision = decision,
                            TotalIterations = iteration,
                            Iterations = iterations,
                            Message = "System recommends changing approach. User intervention needed.",
                            CompletedAt = DateTimeOffset.UtcNow
                        });
                    }

                    // ITERATE - Extract enhanced constraints from reflection
                    if (iterationResult.Insights != null)
                    {
                        var enhancedConstraints = ExtractConstraintsFromInsights(iterationResult.Insights);
                        currentConstraints.AddRange(enhancedConstraints);

                        _logger.LogInformation("📝 Added {Count} enhanced constraints for next iteration",
                            enhancedConstraints.Count);
                    }

                    // Continue to next iteration
                }

                // Max iterations reached
                _logger.LogWarning("⚠️ Maximum iterations ({Max}) reached without completion", MaxIterations);

                return Ok(new CycleResult
                {
                    CycleId = cycleId,
                    Status = "MAX_ITERATIONS_REACHED",
                    FinalDecision = "INCOMPLETE",
                    TotalIterations = MaxIterations,
                    Iterations = iterations,
                    Message = $"Cycle did not complete within {MaxIterations} iterations",
                    CompletedAt = DateTimeOffset.UtcNow
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Orchestration cycle failed with exception");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Executes a single iteration of the PMCR loop.
        /// </summary>
        private async Task<IterationResult> ExecuteIteration(
            string cycleId,
            int iterationNumber,
            string goal,
            List<string> constraints)
        {
            var iteration = new IterationResult
            {
                IterationNumber = iterationNumber,
                StartedAt = DateTimeOffset.UtcNow
            };

            try
            {
                // PHASE 1: PLAN
                _logger.LogInformation("  📋 Phase 1: PLANNING");
                var planResponse = await _planner.GeneratePlanAsync(new PlanRequest
                {
                    Goal = goal,
                    Constraints = { constraints },
                    PreviousFailures = { } // Could add previous failure summaries here
                });

                iteration.Plan = planResponse.PlanJson;
                iteration.PlanFeasibility = planResponse.FeasibilityScore;
                _logger.LogInformation("  ✓ Plan generated (feasibility: {Score:F2})", planResponse.FeasibilityScore);

                // PHASE 2: MAKE
                _logger.LogInformation("  🔨 Phase 2: MAKING");
                var makeResponse = await _maker.ExecuteTaskAsync(new MakerRequest
                {
                    PlanJson = planResponse.PlanJson
                });

                iteration.Artifact = makeResponse.ArtifactData;
                _logger.LogInformation("  ✓ Artifact created");

                // PHASE 3: CHECK
                _logger.LogInformation("  ✅ Phase 3: CHECKING");
                var checkResponse = await _checker.ValidateArtifactAsync(new CheckerRequest
                {
                    Artifact = makeResponse.ArtifactData
                });

                iteration.ValidationReport = checkResponse.Report;
                iteration.ValidationStatus = DetermineValidationStatus(checkResponse.Report);
                _logger.LogInformation("  ✓ Validation complete: {Status}", iteration.ValidationStatus);

                // PHASE 4: REFLECT (always reflect for learning)
                _logger.LogInformation("  🔍 Phase 4: REFLECTING");
                var reflectResponse = await _reflector.ReflectAsync(new ReflectorRequest
                {
                    Plan = planResponse.PlanJson,
                    Result = makeResponse.ArtifactData,
                    Validation = checkResponse.Report
                });

                iteration.Insights = reflectResponse.Insights;
                iteration.Recommendation = ExtractRecommendation(reflectResponse.Insights);
                _logger.LogInformation("  ✓ Reflection complete: {Recommendation}", iteration.Recommendation);

                iteration.CompletedAt = DateTimeOffset.UtcNow;
                iteration.Success = true;

                return iteration;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "  ❌ Iteration {Iteration} failed", iterationNumber);
                iteration.CompletedAt = DateTimeOffset.UtcNow;
                iteration.Success = false;
                iteration.Error = ex.Message;
                return iteration;
            }
        }

        /// <summary>
        /// Determines the validation status from the checker's report.
        /// </summary>
        private string DetermineValidationStatus(string report)
        {
            try
            {
                var jsonDoc = JsonDocument.Parse(report);

                if (jsonDoc.RootElement.TryGetProperty("validation_result", out var validationResult))
                {
                    if (validationResult.TryGetProperty("status", out var status))
                    {
                        return status.GetString()?.ToUpperInvariant() ?? "UNKNOWN";
                    }
                }

                // Fallback to text analysis
                var lowerReport = report.ToLowerInvariant();
                return lowerReport.Contains("\"status\": \"pass\"") ? "PASS" : "FAIL";
            }
            catch
            {
                return "UNKNOWN";
            }
        }

        /// <summary>
        /// Extracts the recommendation from the reflector's insights.
        /// </summary>
        private string ExtractRecommendation(string insights)
        {
            try
            {
                var jsonDoc = JsonDocument.Parse(insights);

                if (jsonDoc.RootElement.TryGetProperty("reflection", out var reflection))
                {
                    if (reflection.TryGetProperty("recommendation", out var recommendation))
                    {
                        if (recommendation.TryGetProperty("action", out var action))
                        {
                            return action.GetString()?.ToUpperInvariant() ?? "ITERATE";
                        }
                    }
                }

                return "ITERATE";
            }
            catch
            {
                return "ITERATE";
            }
        }

        /// <summary>
        /// Determines the next action based on the iteration result.
        /// </summary>
        private string DetermineNextAction(IterationResult iteration)
        {
            // If iteration failed, iterate
            if (!iteration.Success)
            {
                return "ITERATE";
            }

            // If validation passed, accept
            if (iteration.ValidationStatus == "PASS")
            {
                return "ACCEPT";
            }

            // Otherwise, follow the reflector's recommendation
            return iteration.Recommendation ?? "ITERATE";
        }

        /// <summary>
        /// Extracts enhanced constraints from the reflector's insights.
        /// </summary>
        private List<string> ExtractConstraintsFromInsights(string insights)
        {
            var constraints = new List<string>();

            try
            {
                var jsonDoc = JsonDocument.Parse(insights);

                if (jsonDoc.RootElement.TryGetProperty("reflection", out var reflection))
                {
                    if (reflection.TryGetProperty("enhanced_constraints", out var enhancedConstraints))
                    {
                        foreach (var constraint in enhancedConstraints.EnumerateArray())
                        {
                            var constraintText = constraint.GetString();
                            if (!string.IsNullOrWhiteSpace(constraintText))
                            {
                                constraints.Add(constraintText);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not extract constraints from insights");
            }

            return constraints;
        }
    }

    // ============================================================================
    // REQUEST/RESPONSE MODELS
    // ============================================================================

    public class ExecutionRequest
    {
        public required string Goal { get; set; }
        public List<string>? InitialConstraints { get; set; }
    }

    public class CycleResult
    {
        public required string CycleId { get; set; }
        public required string Status { get; set; }
        public required string FinalDecision { get; set; }
        public required int TotalIterations { get; set; }
        public required List<IterationResult> Iterations { get; set; }
        public string? FinalArtifact { get; set; }
        public string? Message { get; set; }
        public DateTimeOffset CompletedAt { get; set; }
    }

    public class IterationResult
    {
        public int IterationNumber { get; set; }
        public DateTimeOffset StartedAt { get; set; }
        public DateTimeOffset CompletedAt { get; set; }
        public bool Success { get; set; }
        public string? Error { get; set; }
        public string? Plan { get; set; }
        public double PlanFeasibility { get; set; }
        public string? Artifact { get; set; }
        public string? ValidationReport { get; set; }
        public string? ValidationStatus { get; set; }
        public string? Insights { get; set; }
        public string? Recommendation { get; set; }
    }
}