// ==============================================================================
// CYCLE_ID: PMCRO-BUILD-FIX-20260207
// PURPOSE: Complete Reflector gRPC Service Implementation
// COPYRIGHT: Tooensure LLC - Proprietary and Confidential
// ==============================================================================
using Grpc.Core;
using ProjectName.Contracts;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ProjectName.ReflectorService.Services
{
    /// <summary>
    /// I AM the Reflector Service. I perform root cause analysis and extract learnings from failures.
    /// </summary>
    public class ReflectorGrpcService : ReflectorAgent.ReflectorAgentBase
    {
        private readonly AIAgent _agent;
        private readonly ILogger<ReflectorGrpcService> _logger;

        public ReflectorGrpcService(
            AIAgent agent,
            ILogger<ReflectorGrpcService> logger)
        {
            _agent = agent;
            _logger = logger;
        }

        /// <summary>
        /// Performs root cause analysis on a cycle's results and extracts actionable insights.
        /// </summary>
        public override async Task<ReflectorResponse> Reflect(
            ReflectorRequest request,
            ServerCallContext context)
        {
            try
            {
                _logger.LogInformation("I AM the Reflector. Performing root cause analysis...");

                var plan = request.Plan;
                var result = request.Result;
                var validation = request.Validation;

                // Build reflection prompt
                var reflectionPrompt = BuildReflectionPrompt(plan, result, validation);

                // Execute reflection using the LLM
                var reflectionResult = await _agent.RunAsync(reflectionPrompt);

                _logger.LogInformation("Reflection complete. Insights length: {Length}",
                    reflectionResult.Text?.Length ?? 0);

                // Structure the insights
                var insights = BuildInsightsReport(reflectionResult.Text ?? "No insights generated");

                return new ReflectorResponse
                {
                    Insights = insights
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "I encountered an error during reflection.");
                throw new RpcException(
                    new Status(StatusCode.Internal, $"Reflection failed: {ex.Message}"));
            }
        }

        /// <summary>
        /// Builds the reflection prompt for the LLM.
        /// </summary>
        private string BuildReflectionPrompt(string plan, string result, string validation)
        {
            return $@"I AM the Reflector Agent. I am the Meta-Analyst who learns from experience.

ORIGINAL PLAN:
{plan}

EXECUTION RESULT:
{result}

VALIDATION REPORT:
{validation}

MY ANALYTICAL PROCESS:
1. ROOT CAUSE ANALYSIS - Why did this succeed or fail?
2. PATTERN RECOGNITION - What patterns do I see?
3. CONSTRAINT EXTRACTION - What new constraints should be added?
4. LEARNING SYNTHESIS - What should the system remember?
5. RECOMMENDATION - Should we ITERATE, ACCEPT, or PIVOT?

SPECIFIC QUESTIONS I MUST ANSWER:
- What was the primary cause of success or failure?
- Were there gaps between the plan and execution?
- What assumptions were incorrect?
- What constraints were violated or missing?
- What would prevent this issue in the next iteration?

OUTPUT FORMAT (JSON):
{{
  ""root_cause_analysis"": {{
    ""primary_cause"": ""The main reason for the outcome"",
    ""contributing_factors"": [
      ""List of contributing factors""
    ],
    ""unexpected_issues"": [
      ""Things that were not anticipated""
    ]
  }},
  ""patterns_identified"": [
    ""Patterns observed in planning, execution, or validation""
  ],
  ""enhanced_constraints"": [
    ""New constraints to add for future iterations""
  ],
  ""learnings"": {{
    ""what_worked"": [
      ""Successful aspects to preserve""
    ],
    ""what_failed"": [
      ""Failed aspects to avoid""
    ],
    ""success_templates"": [
      ""Reusable patterns for future success""
    ]
  }},
  ""recommendation"": {{
    ""action"": ""ITERATE"" or ""ACCEPT"" or ""PIVOT"",
    ""rationale"": ""Why this action is recommended"",
    ""next_steps"": [
      ""Specific actions for the next cycle""
    ]
  }},
  ""memory_updates"": {{
    ""add_to_constraint_history"": [
      ""Constraints learned from this cycle""
    ],
    ""add_to_success_templates"": [
      ""Templates to remember""
    ]
  }},
  ""meta_insights"": ""High-level wisdom extracted from this cycle""
}}

Perform the reflection now and respond ONLY with the JSON output.";
        }

        /// <summary>
        /// Builds a structured insights report from the LLM response.
        /// </summary>
        private string BuildInsightsReport(string llmOutput)
        {
            try
            {
                // Try to parse as JSON first
                var cleanOutput = llmOutput.Trim();

                // Remove markdown code fences if present
                if (cleanOutput.StartsWith("```json"))
                {
                    cleanOutput = cleanOutput
                        .Replace("```json", "")
                        .Replace("```", "")
                        .Trim();
                }
                else if (cleanOutput.StartsWith("```"))
                {
                    cleanOutput = cleanOutput
                        .Replace("```", "")
                        .Trim();
                }

                // Validate it's proper JSON
                var jsonDoc = JsonDocument.Parse(cleanOutput);

                // Add metadata
                var insightsWithMetadata = new
                {
                    reflection = jsonDoc.RootElement,
                    reflected_at = DateTimeOffset.UtcNow,
                    reflector = "ReflectorAgent",
                    version = "1.0",
                    cycle_metadata = new
                    {
                        analysis_depth = "full",
                        confidence = "high"
                    }
                };

                return JsonSerializer.Serialize(insightsWithMetadata, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
            }
            catch (JsonException)
            {
                _logger.LogWarning("LLM output was not valid JSON. Wrapping in structured format.");

                // If parsing fails, create a structured fallback
                var fallbackInsights = new
                {
                    reflection = new
                    {
                        root_cause_analysis = new
                        {
                            primary_cause = "Unable to parse reflection output",
                            contributing_factors = new[] { "LLM did not return valid JSON" },
                            unexpected_issues = new[] { "Output parsing failure" }
                        },
                        raw_reflection_output = llmOutput,
                        parse_error = "LLM did not return valid JSON",
                        recommendation = new
                        {
                            action = ExtractRecommendation(llmOutput),
                            rationale = "Extracted from text analysis",
                            next_steps = new[] { "Review raw output", "Retry with clearer prompt" }
                        }
                    },
                    reflected_at = DateTimeOffset.UtcNow,
                    reflector = "ReflectorAgent",
                    version = "1.0"
                };

                return JsonSerializer.Serialize(fallbackInsights, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
            }
        }

        /// <summary>
        /// Attempts to extract recommendation from text if JSON parsing failed.
        /// </summary>
        private string ExtractRecommendation(string text)
        {
            var lowerText = text.ToLowerInvariant();

            // Look for explicit recommendations
            if (lowerText.Contains("iterate") || lowerText.Contains("retry"))
            {
                return "ITERATE";
            }

            if (lowerText.Contains("accept") || lowerText.Contains("success") || lowerText.Contains("complete"))
            {
                return "ACCEPT";
            }

            if (lowerText.Contains("pivot") || lowerText.Contains("change approach") || lowerText.Contains("different"))
            {
                return "PIVOT";
            }

            // Default to ITERATE if unclear
            return "ITERATE";
        }
    }
}