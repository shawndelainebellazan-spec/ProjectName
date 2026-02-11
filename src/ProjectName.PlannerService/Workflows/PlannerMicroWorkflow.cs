// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.1.0
// CYCLE_ID: PLANNER-LOGIC-20260210
// MISSION: Strategic Synthesis through Native Schema Grounding
// STATUS: HIGH_FIDELITY_WORKFLOW_MANIFESTATION

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;
using ProjectName.Domain.ValueObjects;
using System.Threading.Tasks;

namespace ProjectName.PlannerService.Workflows;

/// <summary>
/// <strong>I AM the Planner's Micro-Workflow.</strong> 
/// <br/>
/// I govern the internal cognitive process of the Strategic Planner. 
/// I deconstruct ambiguous high-level goals into atomic, verifiable execution steps.
/// </summary>
/// <remarks>
/// <strong>MY ARCHITECTURAL LAWS:</strong>
/// 1. <strong>RESEARCH:</strong> I first ground my logic in technical reality.
/// 2. <strong>SYNTHESIZE:</strong> I enforce the C# Domain Schema on the LLM Mind.
/// 3. <strong>OBSERVABILITY:</strong> I define discrete nodes so the Conductor can observe me in the DevUI.
/// </remarks>
public static class PlannerMicroWorkflow
{
    /// <summary>
    /// I manifest the workflow that transforms a raw goal into a machine-readable StrategicPlan.
    /// </summary>
    /// <param name="agent">The Sovereign Planner Agent brain (The Soul).</param>
    /// <returns>A workflow capable of generating high-fidelity blueprints.</returns>
    public static Workflow Create(AIAgent agent)
    {
        // -------------------------------------------------------------------------
        // NODE 1: RESEARCH (The Observational Phase)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Research Step. I use the Agent's tools to gather intelligence
        /// regarding NuGet requirements and architectural risks.
        /// </summary>
        var researchStep = new FunctionExecutor<PlannerState, PlannerState>("Research_Phase", async (state, ctx, ct) =>
        {
            var prompt = $"""
                I AM mission {state.TrailId}.
                TASK: Research the technical requirements for the following goal:
                "{state.UserGoal}"

                Sense the environment and identify:
                1. Required .NET 10 libraries or external MCP tools.
                2. Potential architectural bottlenecks.
                3. Best practices for a Clean Architecture implementation.
                """;

            // I execute a standard run to allow the brain to perform internal tool calls.
            var response = await agent.RunAsync(prompt, cancellationToken: ct).ConfigureAwait(false);

            return state with { ResearchNotes = response.Text ?? "No specific research notes were captured." };
        });

        // -------------------------------------------------------------------------
        // NODE 2: SYNTHESIZE (The Manifestation Phase)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Synthesis Step. I transform intelligence into an atomic blueprint.
        /// </summary>
        var synthesizeStep = new FunctionExecutor<PlannerState, PlannerState>("Synthesis_Phase", async (state, ctx, ct) =>
        {
            var prompt = $"""
                USER_GOAL: {state.UserGoal}
                RESEARCH_CONTEXT: {state.ResearchNotes}

                TASK: Generate an ATOMIC EXECUTION BLUEPRINT. 
                I require a set of discrete steps for the Maker Agent.
                Each step MUST map a logical action to a specific tool (FileSystem, Roslyn, or CliExecutor).
                """;

            // [SOVEREIGN MOVE] NATIVE STRUCTURED OUTPUT
            // I force the LLM to inhabit the schema of the StrategicPlan record.
            // This satisfies the Law of Late-Binding Identity by decoupling the plan from the text.
            var options = new ChatClientAgentRunOptions
            {
                ChatOptions = new ChatOptions
                {
                    ResponseFormat = ChatResponseFormat.ForJsonSchema<StrategicPlan>()
                }
            };

            var response = await agent.RunAsync(prompt, options: options, cancellationToken: ct).ConfigureAwait(false);

            // The framework ensures that the response.Text is valid JSON matching the StrategicPlan schema.
            return state with
            {
                CurrentPlanJson = response.Text ?? "{}",
                IsPlanValid = !string.IsNullOrEmpty(response.Text)
            };
        });

        // -------------------------------------------------------------------------
        // NODE 3: YIELD (The Final Output)
        // -------------------------------------------------------------------------
        var yieldStep = new FunctionExecutor<PlannerState, string>("Final_Yield", (state, ctx, ct) =>
            new ValueTask<string>(state.CurrentPlanJson));

        // -------------------------------------------------------------------------
        // WORKFLOW ASSEMBLY (The Neural Pathways)
        // -------------------------------------------------------------------------
        var builder = new WorkflowBuilder(researchStep);

        // I connect the Senses (Research) to the Mind (Synthesis).
        builder.AddEdge(researchStep, synthesizeStep);

        // I connect the Mind to the Voice (Yield).
        builder.AddEdge(synthesizeStep, yieldStep);

        return builder
            .WithOutputFrom(yieldStep)
            .WithName("Strategic_Planning_Loop") // This handle appears in the DevUI mirror.
            .Build();
    }
}