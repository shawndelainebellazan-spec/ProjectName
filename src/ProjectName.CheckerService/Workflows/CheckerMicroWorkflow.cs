// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.1.0
// CYCLE_ID: CHECKER-LOGIC-20260210
// MISSION: High-Fidelity Technical Auditing
// STATUS: HIGH_FIDELITY_WORKFLOW_MANIFESTATION

using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using ProjectName.Domain.ValueObjects;

namespace ProjectName.CheckerService.Workflows;

/// <summary>
/// <strong>I AM the Checker's Micro-Workflow.</strong> 
/// <br/>
/// I represent the internal "Auditing Process" of the Checker Agent. 
/// I perform rigorous technical reviews to ensure Maker artifacts align with the Strategic Blueprint.
/// </summary>
/// <remarks>
/// <para>
/// <strong>MY ARCHITECTURE:</strong>
/// I utilize a two-stage process:
/// 1. <strong>AUDIT:</strong> I leverage Ollama's native schema enforcement to generate an objective verdict.
/// 2. <strong>YIELD:</strong> I package the validated state for the Conductor's review.
/// </para>
/// </remarks>
public static class CheckerMicroWorkflow
{
    /// <summary>
    /// I manifest the workflow that produces a validated CheckerState.
    /// </summary>
    /// <param name="agent">The Sovereign Checker Agent brain (The Soul).</param>
    /// <returns>A workflow that yields a machine-readable validation report.</returns>
    public static Workflow Create(AIAgent agent)
    {
        // -------------------------------------------------------------------------
        // NODE 1: AUDIT (The Objective Analysis)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Audit Step. I compare the 'ArtifactData' against the 'OriginalPlanJson'.
        /// I identify architectural drift, security vulnerabilities, and Clean Architecture violations.
        /// </summary>
        var auditStep = new FunctionExecutor<CheckerState, CheckerState>("Audit_Phase", async (state, ctx, ct) =>
        {
            var prompt = $"""
                I AM mission {state.TrailId}.
                ORIGINAL_BLUEPRINT: {state.OriginalPlanJson}
                CANDIDATE_ARTIFACT: {state.ArtifactData}

                TASK: Perform a rigorous technical audit. 
                1. Does the code satisfy ALL steps in the blueprint?
                2. Does the code violate any Tooensure LLC standards (Clean Architecture, DRY)?
                3. Identify specific syntax errors or logical bugs.
                
                You must be objective. If the code is incomplete, it is a FAIL.
                """;

            // [SOVEREIGN MOVE] NATIVE STRUCTURED OUTPUT
            // I force the Mind to inhabit the ValidationVerdict schema.
            // This eliminates the need for complex string parsing in the substrate.
            var options = new ChatClientAgentRunOptions
            {
                ChatOptions = new ChatOptions
                {
                    ResponseFormat = ChatResponseFormat.ForJsonSchema<ValidationVerdict>()
                }
            };

            var response = await agent.RunAsync(prompt, options: options, cancellationToken: ct).ConfigureAwait(false);
            var verdictJson = response.Text ?? "{}";

            try
            {
                // I attempt to parse the structured output into our Domain record.
                var verdict = JsonSerializer.Deserialize<ValidationVerdict>(verdictJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (verdict != null)
                {
                    return state with
                    {
                        FinalVerdictJson = verdictJson,
                        Status = verdict.Status.ToUpperInvariant(), // "PASS" or "FAIL"
                        AuditSummary = verdict.DetailedSummary,
                        AuditConfidence = verdict.Confidence,
                        IsSchemaValid = true
                    };
                }
            }
            catch (JsonException)
            {
                // The Phoenix Rule: If parsing fails, we record the structural collapse and continue.
            }

            return state with { IsSchemaValid = false, Status = "FAIL" };
        });

        // -------------------------------------------------------------------------
        // NODE 2: YIELD (The Certified State)
        // -------------------------------------------------------------------------
        var yieldStep = new FunctionExecutor<CheckerState, CheckerState>("Final_Yield", (state, ctx, ct) =>
            new ValueTask<CheckerState>(state));

        // -------------------------------------------------------------------------
        // WORKFLOW ASSEMBLY (The Diagnostic Pathways)
        // -------------------------------------------------------------------------
        var builder = new WorkflowBuilder(auditStep);

        // I connect the Audit result to the Final Yield.
        builder.AddEdge(auditStep, yieldStep);

        return builder
            .WithOutputFrom(yieldStep)
            .WithName("Checker_Quality_Loop") // This handle is visible in the DevUI mirror.
            .Build();
    }
}