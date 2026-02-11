// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.1.0
// CYCLE_ID: MAKER-LOGIC-20260210
// MISSION: Iterative Physical Manifestation of Blueprints
// STATUS: HIGH_FIDELITY_WORKFLOW_MANIFESTATION

using System;
using System.Threading.Tasks;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Workflows;
using Microsoft.Extensions.AI;

namespace ProjectName.MakerService.Workflows;

/// <summary>
/// <strong>I AM the Maker's Micro-Workflow.</strong> 
/// <br/>
/// I represent the "Strange Loop" of creation. I transform JSON blueprints 
/// into verified code through an iterative process of manifestation and sensory audit.
/// </summary>
/// <remarks>
/// <strong>MY ARCHITECTURAL LAWS:</strong>
/// 1. <strong>DRAFT:</strong> I translate strategic thought into initial C# source code.
/// 2. <strong>VERIFY:</strong> I subject my creation to the Roslyn Compiler Expert (via MCP tools).
/// 3. <strong>REFINEMENT:</strong> I treat errors as inputs, never as failures.
/// </remarks>
public static class MakerMicroWorkflow
{
    /// <summary>
    /// I manifest the workflow that drives the Maker Agent's self-correction loop.
    /// </summary>
    /// <param name="agent">The Sovereign Maker Agent brain (The Soul).</param>
    /// <returns>A workflow that yields a verified code artifact.</returns>
    public static Workflow Create(AIAgent agent)
    {
        // -------------------------------------------------------------------------
        // NODE 1: DRAFT (The Primary Manifestation)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Drafting Step. I deconstruct the JSON blueprint and write 
        /// the physical C# files into the project substrate.
        /// </summary>
        var draftStep = new FunctionExecutor<MakerState, MakerState>("Draft_Phase", async (state, ctx, ct) =>
        {
            var prompt = $"""
                I AM executing mission {state.TrailId}.
                MY BLUEPRINT: {state.PlanJson}

                TASK: Generate the physical C# code required by this plan. 
                Use your 'WriteFile' tool to manifest the code on disk. 
                Output the source code of the primary file in your final response.
                """;

            // I execute the brain to perform the physical writes and generate text.
            var response = await agent.RunAsync(prompt, cancellationToken: ct).ConfigureAwait(false);

            return state with
            {
                CurrentArtifact = response.Text ?? "ERROR: No code was generated.",
                IsVerified = false
            };
        });

        // -------------------------------------------------------------------------
        // NODE 2: VERIFY (The Sensory Audit)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Verification Step. I use the Roslyn MCP Tool to perform 
        /// an objective analysis of the syntax and logic.
        /// </summary>
        var verifyStep = new FunctionExecutor<MakerState, MakerState>("Verify_Phase", async (state, ctx, ct) =>
        {
            var prompt = $@"I require a technical audit of the following code:
                            ---------------------------------------------------------
                            {state.CurrentArtifact}
                            ---------------------------------------------------------
                            Use your 'CheckCompilation' tool. Identify all errors.";

            var response = await agent.RunAsync(prompt, cancellationToken: ct).ConfigureAwait(false);

            // Logic to interpret the Roslyn tool's result.
            // We look for the "Success" signal in the structured tool output.
            bool success = response.Text?.Contains("\"Success\": true") ?? false;

            return state with
            {
                LastVerificationReport = response.Text ?? "No verification report available.",
                IsVerified = success
            };
        });

        // -------------------------------------------------------------------------
        // NODE 3: REFINE (The self-Correction Loop)
        // -------------------------------------------------------------------------
        /// <summary>
        /// I AM the Refinement Step. I implement the Phoenix Rule. 
        /// I consume the LastVerificationReport to fix the CurrentArtifact.
        /// </summary>
        var refineStep = new FunctionExecutor<MakerState, MakerState>("Refine_Phase", async (state, ctx, ct) =>
        {
            var prompt = $@"My previous manifestation contained errors.
                            VERIFICATION_REPORT: {state.LastVerificationReport}
                            
                            TASK: Refactor and fix the CurrentArtifact to resolve these errors. 
                            Update the files on disk and provide the corrected source.";

            var response = await agent.RunAsync(prompt, cancellationToken: ct).ConfigureAwait(false);

            return state with
            {
                CurrentArtifact = response.Text ?? state.CurrentArtifact,
                CorrectionAttempts = state.CorrectionAttempts + 1
            };
        });

        // -------------------------------------------------------------------------
        // NODE 4: YIELD (The Finished State)
        // -------------------------------------------------------------------------
        var yieldStep = new FunctionExecutor<MakerState, MakerState>("Final_Yield", (state, ctx, ct) =>
            new ValueTask<MakerState>(state));

        // -------------------------------------------------------------------------
        // WORKFLOW ASSEMBLY (The Strange Loop)
        // -------------------------------------------------------------------------
        var builder = new WorkflowBuilder(draftStep);

        // Draft -> Verify
        builder.AddEdge(draftStep, verifyStep);

        // Verify -> Switch logic for recursion or exit
        builder.AddSwitch(verifyStep, s =>
        {
            // If the code is verified or we have reached the iteration limit (3 attempts), exit to yield.
            s.AddCase<MakerState>(st => st.IsVerified || st.CorrectionAttempts >= 3, yieldStep);

            // Otherwise, iterate back to refinement.
            s.WithDefault(refineStep);
        });

        // Refine -> Verify (Closing the loop)
        builder.AddEdge(refineStep, verifyStep);

        return builder
            .WithOutputFrom(yieldStep)
            .WithName("Maker_Manifestation_Loop")
            .Build();
    }
}