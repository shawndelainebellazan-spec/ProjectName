// ==============================================================================
// CYCLE_ID: PMCRO-BUILD-FIX-20260207
// PURPOSE: Complete Checker gRPC Service Implementation
// COPYRIGHT: Tooensure LLC - Proprietary and Confidential
// ==============================================================================
using Grpc.Core;
using ProjectName.Contracts;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ProjectName.CheckerService.Services
{
    /// <summary>
    /// I AM the Checker Service. I validate artifacts against plans and enforce quality standards.
    /// </summary>
    public class CheckerGrpcService : CheckerAgent.CheckerAgentBase
    {
        private readonly AIAgent _agent;
        private readonly ILogger<CheckerGrpcService> _logger;

        public CheckerGrpcService(
            AIAgent agent,
            ILogger<CheckerGrpcService> logger)
        {
            _agent = agent;
            _logger = logger;
        }

        /// <summary>
        /// Validates an artifact against the original plan and quality criteria.
        /// </summary>
        public override async Task<CheckerResponse> ValidateArtifact(
            CheckerRequest request,
            ServerCallContext context)
        {
            try
            {
                _logger.LogInformation("I AM the Checker. Validating artifact...");

                var artifact = request.Artifact;

                // Build validation prompt
                var validationPrompt = BuildValidationPrompt(artifact);

                // Execute validation using the LLM
                var result = await _agent.RunAsync(validationPrompt);

                _logger.LogInformation("Validation complete. Result length: {Length}",
                    result.Text?.Length ?? 0);

                // Structure the validation report
                var report = BuildValidationReport(result.Text ?? "No validation output");

                return new CheckerResponse
                {
                    Report = report
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "I encountered an error during validation.");
                throw new RpcException(
                    new Status(StatusCode.Internal, $"Validation failed: {ex.Message}"));
            }
        }

        /// <summary>
        /// Builds the validation prompt for the LLM.
        /// </summary>
        private string BuildValidationPrompt(string artifact)
        {
            return $@"I AM the Checker Agent. I am the gatekeeper of quality.

ARTIFACT TO VALIDATE:
{artifact}

MY VALIDATION CRITERIA:
1. CORRECTNESS - Does the artifact meet the stated requirements?
2. COMPLETENESS - Are all required components present?
3. QUALITY - Does it follow best practices and standards?
4. CONSISTENCY - Is the implementation internally consistent?
5. SECURITY - Are there any obvious security issues?

VALIDATION PROCESS:
1. Parse the artifact JSON to understand what was created
2. Check each criterion systematically
3. Identify any issues, errors, or missing elements
4. Determine overall PASS or FAIL status

OUTPUT FORMAT (JSON):
{{
  ""status"": ""PASS"" or ""FAIL"",
  ""overall_score"": 0-100,
  ""criteria_results"": {{
    ""correctness"": {{ ""pass"": true/false, ""notes"": ""..."" }},
    ""completeness"": {{ ""pass"": true/false, ""notes"": ""..."" }},
    ""quality"": {{ ""pass"": true/false, ""notes"": ""..."" }},
    ""consistency"": {{ ""pass"": true/false, ""notes"": ""..."" }},
    ""security"": {{ ""pass"": true/false, ""notes"": ""..."" }}
  }},
  ""issues_found"": [
    ""List of specific issues""
  ],
  ""recommendations"": [
    ""List of improvement suggestions""
  ],
  ""summary"": ""Brief overall assessment""
}}

Perform the validation now and respond ONLY with the JSON output.";
        }

        /// <summary>
        /// Builds a structured validation report from the LLM response.
        /// </summary>
        private string BuildValidationReport(string llmOutput)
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
                var reportWithMetadata = new
                {
                    validation_result = jsonDoc.RootElement,
                    validated_at = DateTimeOffset.UtcNow,
                    validator = "CheckerAgent",
                    version = "1.0"
                };

                return JsonSerializer.Serialize(reportWithMetadata, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
            }
            catch (JsonException)
            {
                _logger.LogWarning("LLM output was not valid JSON. Wrapping in structured format.");

                // If parsing fails, wrap the raw output
                var fallbackReport = new
                {
                    validation_result = new
                    {
                        status = DetermineStatusFromText(llmOutput),
                        overall_score = 0,
                        raw_validation_output = llmOutput,
                        parse_error = "LLM did not return valid JSON"
                    },
                    validated_at = DateTimeOffset.UtcNow,
                    validator = "CheckerAgent",
                    version = "1.0"
                };

                return JsonSerializer.Serialize(fallbackReport, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
            }
        }

        /// <summary>
        /// Attempts to determine PASS/FAIL status from text if JSON parsing failed.
        /// </summary>
        private string DetermineStatusFromText(string text)
        {
            var lowerText = text.ToLowerInvariant();

            // Look for explicit status indicators
            if (lowerText.Contains("\"status\": \"pass\"") ||
                lowerText.Contains("status: pass"))
            {
                return "PASS";
            }

            if (lowerText.Contains("\"status\": \"fail\"") ||
                lowerText.Contains("status: fail"))
            {
                return "FAIL";
            }

            // Look for positive/negative indicators
            var positiveIndicators = new[] { "passed", "success", "correct", "valid", "acceptable" };
            var negativeIndicators = new[] { "failed", "error", "incorrect", "invalid", "issue", "problem" };

            var positiveCount = positiveIndicators.Count(ind => lowerText.Contains(ind));
            var negativeCount = negativeIndicators.Count(ind => lowerText.Contains(ind));

            return negativeCount > positiveCount ? "FAIL" : "PASS";
        }
    }
}