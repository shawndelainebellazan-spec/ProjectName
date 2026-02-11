// Copyright (c) Tooensure LLC. All rights reserved.

using System.Collections.Generic;

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// <strong>I AM the Strategic Plan.</strong> 
/// <br/>
/// I am the primary output of the Planner Agent. I represent the architectural blueprint 
/// for achieving a specific goal within the PMCR-O loop.
/// </summary>
public sealed record StrategicPlan
{
    /// <summary>I AM the high-level summary of the architectural approach.</summary>
    public string Summary { get; init; } = string.Empty;

    /// <summary>
    /// I AM the Atomic Steps. 
    /// Each step represents a discrete task for the Maker Agent to execute.
    /// </summary>
    public List<PlanStep> Steps { get; init; } = [];

    /// <summary>
    /// I AM the Success Criteria.
    /// These are the measurable benchmarks the Checker Agent will use to audit the results.
    /// </summary>
    public List<string> SuccessCriteria { get; init; } = [];
}

/// <summary>
/// <strong>I AM a single Plan Step.</strong>
/// <br/>
/// I map a specific action to a specific tool in the Agent's toolset.
/// </summary>
public sealed record PlanStep
{
    /// <summary>I AM the sequence identifier for this step.</summary>
    public int Id { get; init; }

    /// <summary>I AM the logical action to perform (e.g., "Create Repository Pattern").</summary>
    public string Action { get; init; } = string.Empty;

    /// <summary>I AM the specific tool required (e.g., "FileSystem", "Roslyn").</summary>
    public string ToolToUse { get; init; } = string.Empty;

    /// <summary>I AM the expected outcome of this specific action.</summary>
    public string ExpectedOutcome { get; init; } = string.Empty;
}

/// <summary>
/// <strong>I AM the Validation Verdict.</strong>
/// <br/>
/// I am the primary output of the Checker Agent. I represent a rigorous, 
/// non-biased audit of the Maker's artifacts.
/// </summary>
public sealed record ValidationVerdict
{
    /// <summary>
    /// I AM the final Status. 
    /// Valid values: "PASS", "FAIL".
    /// </summary>
    public string Status { get; init; } = "FAIL";

    /// <summary>I AM the subjective confidence (0.0 to 1.0) in this audit verdict.</summary>
    public double Confidence { get; init; }

    /// <summary>I AM the list of identified violations, bugs, or architectural deviations.</summary>
    public List<string> IssuesFound { get; init; } = [];

    /// <summary>I AM the detailed technical justification for this verdict.</summary>
    public string DetailedSummary { get; init; } = string.Empty;
}

/// <summary>
/// <strong>I AM the Reflection Report.</strong>
/// <br/>
/// I am the primary output of the Reflector Agent. I represent the wisdom 
/// extracted from a completed (or failed) PMCR-O cycle.
/// </summary>
public sealed record ReflectionReport
{
    /// <summary>I AM the Root Cause analysis of why the cycle succeeded or failed.</summary>
    public string RootCause { get; init; } = string.Empty;

    /// <summary>
    /// I AM the Enhanced Constraints. 
    /// I provide new rules for the next iteration to prevent repeating previous errors.
    /// </summary>
    public List<string> EnhancedConstraints { get; init; } = [];

    /// <summary>
    /// I AM the Recommended Action. 
    /// Commands the Conductor: "ACCEPT", "ITERATE", or "PIVOT".
    /// </summary>
    public string RecommendedAction { get; init; } = "ITERATE";

    /// <summary>I AM the logical rationale for the recommended path forward.</summary>
    public string Rationale { get; init; } = string.Empty;
}