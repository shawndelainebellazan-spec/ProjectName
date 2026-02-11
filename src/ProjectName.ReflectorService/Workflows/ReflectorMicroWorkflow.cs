// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.1.0
// MISSION: Synthesis of Architectural Wisdom and Loop Control
// STATUS: HIGH_FIDELITY_WORKFLOW_MANIFESTATION

using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using ProjectName.Domain.ValueObjects;

namespace ProjectName.ReflectorService.Workflows;

/// <summary>
/// <strong>I AM the Reflector's Micro-Workflow.</strong> 
/// <br/>
/// I represent the metabolic center of the PMCR-O cycle. I deconstruct the delta 
/// between intent and reality to synthesize the "Enhanced Constraints" that prevent 
/// architectural drift and ensure iterative learning.
/// </summary>
/// <remarks>
/// <para>
/// <strong>MY ARCHITECTURAL LAWS:</strong>
/// I implement a single-stage high-fidelity analysis loop:
/// 1. <strong>METABOLIZE:</strong> I leverage Ollama's native schema enforcement to generate an objective Reflection Report.
/// 2. <strong>YIELD:</strong> I provide the "Wisdom Data" required for the Conductor to make the final "Strange Loop" decision.
/// </para>
/// </remarks>
public static class ReflectorMicroWorkflow
{
    /// <summary>
    /// I manifest the workflow that transforms raw failure or success data into structured wisdom.
    /// </summary>
    /// <param name="agent">The Sovereign Reflector Agent brain (The Soul).</param>
    /// <returns>A workflow that yields a wisdom-grounded ReflectorState.</returns>
    public static Workflow Create(AIAgent agent)
    {
        // -------------------------------------------------------------------------
        // NODE 1: REFLECT (The Wisdom Extraction)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Reflection Step. I perform Root Cause Analysis on the cycle's history.
        /// I decide if the mission is ready for the Source or needs another iteration.
        /// </summary>
        var reflectStep = new FunctionExecutor<ReflectorState, ReflectorState>("Reflection_Phase", async (state, ctx, ct) =>
        {
            var prompt = $"""
                I AM mission {state.TrailId}.
                
                HISTORICAL CONTEXT OF THIS CYCLE:
                - STRATEGIC_PLAN: {state.OriginalPlan}
                - MAKER_RESULT: {state.ExecutionResult}
                - CHECKER_VERDICT: {state.ValidationReport}

                TASK: Perform Root Cause Analysis (RCA). 
                1. If the audit failed, identify the exact reason: Was it a constraint violation, a logic error, or a tool failure?
                2. If the audit passed, identify the reusable pattern for future missions.
                3. Synthesize 'Enhanced Constraints'—new rules that will prevent these specific issues in the next loop.
                4. COMMAND the Conductor by setting 'RecommendedAction' to: 
                   - 'ACCEPT' if the Checker passed and the Source's intent is perfectly manifested.
                   - 'ITERATE' if the logic is sound but the implementation needs minor technical corrections.
                   - 'PIVOT' if the strategy itself is flawed and a new plan is required from the Planner.
                """;

            // [SOVEREIGN MOVE] NATIVE STRUCTURED OUTPUT
            // I force the Mind to inhabit the ReflectionReport schema defined in the Domain layer.
            // This satisfies the Phoenix Rule: failure is converted into structured data for the next turn.
            var options = new ChatClientAgentRunOptions
            {
                ChatOptions = new ChatOptions
                {
                    ResponseFormat = ChatResponseFormat.ForJsonSchema<ReflectionReport>()
                }
            };

            var response = await agent.RunAsync(prompt, options: options, cancellationToken: ct).ConfigureAwait(false);
            var reportJson = response.Text ?? "{}";

            try
            {
                // I map the brain's structured wisdom back into the substrate state handles.
                var report = JsonSerializer.Deserialize<ReflectionReport>(reportJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (report != null)
                {
                    return state with
                    {
                        FinalInsightsJson = reportJson,
                        RecommendedAction = report.RecommendedAction.ToUpperInvariant(),
                        ReflectionSummary = report.Rationale,
                        RootCauseAnalysis = report.RootCause,
                        IsJsonValid = true
                    };
                }
            }
            catch (JsonException)
            {
                // Logic for the Phoenix Rule: If the brain fails to follow schema, we default to ITERATE to try again.
            }

            return state with { IsJsonValid = false, RecommendedAction = "ITERATE" };
        });

        // -------------------------------------------------------------------------
        // NODE 2: YIELD (The Metabolic Output)
        // -------------------------------------------------------------------------
        var yieldStep = new FunctionExecutor<ReflectorState, ReflectorState>("Final_Yield", (state, ctx, ct) =>
            new ValueTask<ReflectorState>(state));

        // -------------------------------------------------------------------------
        // WORKFLOW ASSEMBLY (The Metabolic Pathways)
        // -------------------------------------------------------------------------
        var builder = new WorkflowBuilder(reflectStep);

        // I connect the metabolic analysis to the final yield.
        builder.AddEdge(reflectStep, yieldStep);

        return builder
            .WithOutputFrom(yieldStep)
            .WithName("Metabolic_Reflection_Loop") // This handle allows the Conductor to observe the wisdom extraction in the DevUI.
            .Build();
    }
}