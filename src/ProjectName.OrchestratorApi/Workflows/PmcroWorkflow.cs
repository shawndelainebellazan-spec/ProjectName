// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.3.0
// MISSION: Manifestation of the PMCR-O Persistent Symphony
// STATUS: HIGH_FIDELITY_ORCHESTRATION_LOGIC

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Agents.AI.Workflows.Execution;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.AI;
using ProjectName.Domain.ValueObjects;
using ProjectName.Contracts;

namespace ProjectName.OrchestratorApi.Workflows;

/// <summary>
/// <strong>I AM the PMCR-O Persistent Symphony.</strong> 
/// <br/>
/// I am the high-level orchestrator of the Sovereign Staff. I manage the recursive loop 
/// that transforms a Seed Intent into a verified, reflected artifact.
/// </summary>
/// <remarks>
/// <strong>MY ARCHITECTURAL LAWS:</strong>
/// 1. <strong>LINEAGE:</strong> I pass the CognitiveFrame through every node to maintain historical continuity.
/// 2. <strong>SOVEREIGNTY:</strong> I pause for Human verification (The Gate) before physical manifestation.
/// 3. <strong>LEARNING:</strong> I utilize the Reflector's metabolic data to drive the Switch logic.
/// </remarks>
public static class PmcroWorkflow
{
    /// <summary>
    /// <strong>The Neural Symphony.</strong>
    /// </summary>
    /// <param name="sp">The service provider to resolve gRPC staff clients.</param>
    /// <param name="trailId">The unique identifier for the mission's persistent ledger.</param>
    /// <returns>A configured MAF Workflow instance.</returns>
    public static Workflow Create(IServiceProvider sp, Guid trailId)
    {
        // STAFF RESOLUTION (Resolving the gRPC nervous system handles)
        var planner = sp.GetRequiredService<PlannerAgent.PlannerAgentClient>();
        var maker = sp.GetRequiredService<MakerAgent.MakerAgentClient>();
        var checker = sp.GetRequiredService<CheckerAgent.CheckerAgentClient>();
        var reflector = sp.GetRequiredService<ReflectorAgent.ReflectorAgentClient>();

        // -------------------------------------------------------------------------
        // NODE 1: PLAN (Phase 1)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Planning Phase. I invoke the Strategic Planner to deconstruct the goal.
        /// </summary>
        var planStep = new FunctionExecutor<CognitiveFrame, CognitiveFrame>("Plan_Phase", async (frame, ctx, ct) =>
        {
            var planRequest = new PlanRequest { Goal = frame.WorkingMemory.CurrentGoal };
            planRequest.Constraints.AddRange(frame.WorkingMemory.ActiveConstraints);

            // I call the remote Planner Agent via the gRPC substrate.
            var response = await planner.GeneratePlanAsync(planRequest, cancellationToken: ct);

            // I update the frame with the new blueprint.
            return frame with
            {
                WorkingMemory = frame.WorkingMemory with
                {
                    IntermediateResults = new Dictionary<string, object>(frame.WorkingMemory.IntermediateResults)
                    {
                        ["StrategicPlan"] = response.PlanJson
                    }
                },
                Context = frame.Context with
                {
                    CurrentPhase = "PLANNING_COMPLETE",
                    TotalTokensUsed = frame.Context.TotalTokensUsed + 1000 // Sample usage tracking
                }
            };
        });

        // -------------------------------------------------------------------------
        // NODE 2: HUMAN_GATE (The Sovereignty Check)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Approval Gate. I suspend execution until the Human Source accepts the plan.
        /// </summary>
        var approvalStep = new FunctionExecutor<CognitiveFrame, CognitiveFrame>("Human_Approval_Gate", async (frame, ctx, ct) =>
        {
            var planJson = frame.WorkingMemory.IntermediateResults["StrategicPlan"].ToString() ?? "{}";

            // I send a RequestInfoEvent to the Orchestrator Controller.
            await ctx.SendMessageAsync(new ApprovalRequest(planJson, "Plan synthesized. Awaiting Source verification."), cancellationToken: ct);

            return frame with { Context = frame.Context with { CurrentPhase = "AWAITING_HUMAN_APPROVAL" } };
        });

        // -------------------------------------------------------------------------
        // NODE 3: MAKE (Phase 2)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Manifestation Phase. I invoke the Maker Agent to turn the plan into code.
        /// </summary>
        var makeStep = new FunctionExecutor<CognitiveFrame, CognitiveFrame>("Make_Phase", async (frame, ctx, ct) =>
        {
            var planJson = frame.WorkingMemory.IntermediateResults["StrategicPlan"].ToString() ?? "{}";
            var makeRequest = new MakerRequest { PlanJson = planJson, TrailId = trailId.ToString() };

            // I call the remote Maker Agent via gRPC.
            var response = await maker.ExecuteTaskAsync(makeRequest, cancellationToken: ct);

            return frame with
            {
                WorkingMemory = frame.WorkingMemory with
                {
                    IntermediateResults = new Dictionary<string, object>(frame.WorkingMemory.IntermediateResults)
                    {
                        ["MakerResult"] = response.ArtifactData
                    }
                },
                Context = frame.Context with { CurrentPhase = "MANIFESTATION_COMPLETE" }
            };
        });

        // -------------------------------------------------------------------------
        // NODE 4: CHECK (Phase 3)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Audit Phase. I invoke the Checker Agent to verify the Maker's work.
        /// </summary>
        var checkStep = new FunctionExecutor<CognitiveFrame, CognitiveFrame>("Check_Phase", async (frame, ctx, ct) =>
        {
            var artifact = frame.WorkingMemory.IntermediateResults["MakerResult"].ToString() ?? "";
            var plan = frame.WorkingMemory.IntermediateResults["StrategicPlan"].ToString() ?? "{}";
            var checkRequest = new CheckerRequest { Artifact = artifact, OriginalPlanJson = plan, TrailId = trailId.ToString() };

            // I call the remote Checker Agent via gRPC.
            var response = await checker.ValidateArtifactAsync(checkRequest, cancellationToken: ct);

            return frame with
            {
                WorkingMemory = frame.WorkingMemory with
                {
                    IntermediateResults = new Dictionary<string, object>(frame.WorkingMemory.IntermediateResults)
                    {
                        ["CheckerVerdict"] = response.ReportJson
                    }
                },
                Context = frame.Context with { CurrentPhase = "AUDIT_COMPLETE" }
            };
        });

        // -------------------------------------------------------------------------
        // NODE 5: REFLECT (Phase 4)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Reflection Phase. I invoke the Reflector to metabolize the cycle's success/failure.
        /// </summary>
        var reflectStep = new FunctionExecutor<CognitiveFrame, CognitiveFrame>("Reflect_Phase", async (frame, ctx, ct) =>
        {
            var plan = frame.WorkingMemory.IntermediateResults["StrategicPlan"].ToString() ?? "{}";
            var result = frame.WorkingMemory.IntermediateResults["MakerResult"].ToString() ?? "";
            var verdict = frame.WorkingMemory.IntermediateResults["CheckerVerdict"].ToString() ?? "{}";

            var reflectRequest = new ReflectorRequest { Plan = plan, Result = result, Validation = verdict, TrailId = trailId.ToString() };

            // I call the remote Reflector Agent via gRPC.
            var response = await reflector.ReflectAsync(reflectRequest, cancellationToken: ct);

            return frame with
            {
                WorkingMemory = frame.WorkingMemory with
                {
                    IntermediateResults = new Dictionary<string, object>(frame.WorkingMemory.IntermediateResults)
                    {
                        ["ReflectionInsights"] = response.InsightsJson,
                        ["NextAction"] = response.RecommendedAction // COMMAND: ACCEPT, ITERATE, or PIVOT
                    }
                },
                Context = frame.Context with { CurrentPhase = "REFLECTION_COMPLETE" }
            };
        });

        // -------------------------------------------------------------------------
        // NODE 6: FINALIZE (The Ready State)
        // -------------------------------------------------------------------------
        var finalizeStep = new FunctionExecutor<CognitiveFrame, CognitiveFrame>("Finalize_Orchestration", (frame, ctx, ct) =>
            new ValueTask<CognitiveFrame>(frame with { Context = frame.Context with { CurrentPhase = "COMPLETED" } }));

        // -------------------------------------------------------------------------
        // WORKFLOW ASSEMBLY (Establishing the Strange Loop)
        // -------------------------------------------------------------------------
        var builder = new WorkflowBuilder(planStep);

        // Path: Plan -> Approval Gate
        builder.AddEdge(planStep, approvalStep);

        // [SOVEREIGN BRIDGE] I define the external call for Human intervention.
        // The workflow will pause here until an ExternalResponse is received.
        builder.AddExternalCall<ApprovalRequest, ApprovalResponse>(approvalStep, "HumanApproval");

        // Path: Approval -> Make -> Check -> Reflect
        builder.AddEdge(approvalStep, makeStep);
        builder.AddEdge(makeStep, checkStep);
        builder.AddEdge(checkStep, reflectStep);

        // [THE DECISION VALVE] I use the Reflector's command to steer the loop.
        builder.AddSwitch(reflectStep, s =>
        {
            // If Wisodm says "ACCEPT", we finish the mission.
            s.AddCase<CognitiveFrame>(f => f.WorkingMemory.IntermediateResults["NextAction"].ToString() == "ACCEPT", finalizeStep);

            // If Wisdom says "PIVOT", we return to the Planner for a new strategy.
            s.AddCase<CognitiveFrame>(f => f.WorkingMemory.IntermediateResults["NextAction"].ToString() == "PIVOT", planStep);

            // Default: "ITERATE". Return to the Maker to refine the implementation.
            s.WithDefault(makeStep);
        });

        return builder
            .WithOutputFrom(finalizeStep)
            .WithName("Sovereign_PMCRO_Symphony")
            .Build();
    }
}