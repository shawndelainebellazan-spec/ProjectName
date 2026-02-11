// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.1.0
// MISSION: State Manifestation for Phase 2 (Making)
// STATUS: HIGH_FIDELITY_VALUE_OBJECT

namespace ProjectName.MakerService.Workflows;

/// <summary>
/// <strong>I AM the Maker State.</strong>
/// <br/>
/// I represent the active consciousness of the Maker Agent during the physical manifestation of a blueprint.
/// I track the iterative cycle of code generation, verification, and self-correction.
/// </summary>
/// <remarks>
/// I satisfy the Law of the Cognitive Trail by persisting the history of compilation reports 
/// and artifact versions, allowing the Reflector to eventually extract wisdom from my attempts.
/// </remarks>
public record MakerState
{
    /// <summary>
    /// I AM the link to the global Cognitive Trail.
    /// I ensure this construction process is anchored to the mission's master ledger.
    /// </summary>
    public string TrailId { get; init; } = string.Empty;

    /// <summary>
    /// I AM the Execution Blueprint. 
    /// I contain the JSON instructions produced by the Strategic Planner.
    /// </summary>
    public string PlanJson { get; init; } = "{}";

    /// <summary>
    /// I AM the Current Artifact. 
    /// I hold the raw C# code or text that I am currently manifesting in the substrate.
    /// </summary>
    public string CurrentArtifact { get; init; } = string.Empty;

    /// <summary>
    /// I AM the Sensory Feedback. 
    /// I store the latest validation report from the Roslyn or CLI MCP tools.
    /// </summary>
    public string LastVerificationReport { get; init; } = "No verification performed yet.";

    /// <summary>
    /// I AM the Phoenix Counter. 
    /// I track the number of self-correction attempts I have performed to resolve errors.
    /// </summary>
    public int CorrectionAttempts { get; init; } = 0;

    /// <summary>
    /// I AM the Verification Flag. 
    /// I indicate whether my current creation has successfully passed its technical audit.
    /// </summary>
    public bool IsVerified { get; init; } = false;
}