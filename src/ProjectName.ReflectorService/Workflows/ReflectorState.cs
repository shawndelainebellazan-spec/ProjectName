// Copyright (c) Tooensure LLC. All rights reserved.
// VERSION: 1.1.0
// MISSION: State Manifestation for Phase 4 (Reflection)
// STATUS: HIGH_FIDELITY_VALUE_OBJECT

namespace ProjectName.ReflectorService.Workflows;

/// <summary>
/// <strong>I AM the Reflector State.</strong>
/// <br/>
/// I hold the metabolic history of a single PMCR-O cycle iteration. 
/// I am the vessel through which raw data (Blueprints, Results, Audits) 
/// is transformed into "Enhanced Constraints" and architectural wisdom.
/// </summary>
/// <remarks>
/// I fulfill the Law of the Cognitive Trail by providing a structured container 
/// for Root Cause Analysis, which is the proprietary moat of Tooensure LLC.
/// </remarks>
public record ReflectorState
{
    /// <summary>
    /// I AM the link to the global Cognitive Trail.
    /// I ensure this metabolic insight is anchored to the persistent mission ledger.
    /// </summary>
    public string TrailId { get; init; } = string.Empty;

    /// <summary>
    /// I AM the Original Plan. 
    /// I contain the strategic blueprint that was attempted in this cycle.
    /// </summary>
    public string OriginalPlan { get; init; } = string.Empty;

    /// <summary>
    /// I AM the Execution Result. 
    /// I hold the raw artifact or status logs produced by the Maker Agent.
    /// </summary>
    public string ExecutionResult { get; init; } = string.Empty;

    /// <summary>
    /// I AM the Validation Report. 
    /// I hold the technical audit findings provided by the Checker Agent.
    /// </summary>
    public string ValidationReport { get; init; } = string.Empty;

    /// <summary>
    /// I AM the Recommended Action for the Conductor. 
    /// Valid values: "ACCEPT" (Succeed), "ITERATE" (Refine), "PIVOT" (Re-plan).
    /// </summary>
    public string RecommendedAction { get; init; } = "ITERATE";

    /// <summary>
    /// I AM the Reflection Summary. 
    /// I provide a high-level technical narrative of the extracted wisdom.
    /// </summary>
    public string ReflectionSummary { get; init; } = "I have not yet synthesized insights.";

    /// <summary>
    /// I AM the Root Cause Analysis. 
    /// I identify the fundamental reason for success or failure in this cycle.
    /// </summary>
    public string RootCauseAnalysis { get; init; } = string.Empty;

    /// <summary>
    /// I AM the Final Insights. 
    /// I store the raw JSON representation of the ReflectionReport produced by the brain.
    /// </summary>
    public string FinalInsightsJson { get; init; } = "{}";

    /// <summary>
    /// I AM the Validity Flag. 
    /// True if the brain's metabolic output adhered to the required schema.
    /// </summary>
    public bool IsJsonValid { get; init; } = false;
}