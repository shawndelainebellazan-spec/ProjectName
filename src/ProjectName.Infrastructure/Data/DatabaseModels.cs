namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// I AM a Cognitive Trail. I represent an entire session's cognitive journey.
/// </summary>
public class CognitiveTrail
{
    public Guid TrailId { get; set; }
    public Guid SessionId { get; set; }
    public string InitialIntent { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string Status { get; set; } = "IN_PROGRESS"; // IN_PROGRESS, COMPLETED, FAILED

    // Navigation Properties
    public List<Cycle> Cycles { get; set; } = new();
}

/// <summary>
/// I AM a Cycle. I represent one complete PMCR-O loop iteration.
/// </summary>
public class Cycle
{
    public Guid CycleId { get; set; }
    public int CycleNumber { get; set; }
    public string Goal { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string? FinalStatus { get; set; } // PASS, FAIL, ITERATE, PIVOT
    public int IterationCount { get; set; } = 0;

    // Navigation Properties
    public List<AgentExecution> AgentExecutions { get; set; } = new();
}

/// <summary>
/// I AM an Agent Execution. I represent one agent's work within a cycle.
/// </summary>
public class AgentExecution
{
    public Guid ExecutionId { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public string AgentRole { get; set; } = string.Empty; // PLANNER, MAKER, CHECKER, REFLECTOR, ORCHESTRATOR
    public string Phase { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public string? InputData { get; set; } // JSON
    public string? OutputData { get; set; } // JSON
    public string? TraceId { get; set; } // OpenTelemetry Trace ID
    public int? TokensUsed { get; set; }
    public long? DurationMs { get; set; }
}

/// <summary>
/// I AM a Validation Result. I represent the Checker's verdict.
/// </summary>
public class ValidationResult
{
    public Guid ValidationId { get; set; }
    public bool Passed { get; set; }
    public double? Confidence { get; set; }
    public string? IssuesJson { get; set; } // JSON array
    public string? PassedCriteriaJson { get; set; } // JSON array
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// I AM a Reflection Analysis. I represent the Reflector's deep analysis.
/// </summary>
public class ReflectionAnalysis
{
    public Guid ReflectionId { get; set; }
    public string RootCause { get; set; } = string.Empty;
    public string? LearningJson { get; set; } // JSON object
    public string Decision { get; set; } = string.Empty; // ITERATE, ACCEPT, PIVOT
    public double? Confidence { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public List<LearnedConstraint> EnhancedConstraints { get; set; } = new();
}

/// <summary>
/// I AM a Learned Constraint. I represent wisdom extracted from failures.
/// </summary>
public class LearnedConstraint
{
    public Guid ConstraintId { get; set; }
    public string ConstraintText { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty; // REFLECTOR, USER, SYSTEM
    public string Priority { get; set; } = "MEDIUM"; // LOW, MEDIUM, HIGH, CRITICAL
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// I AM a Success Pattern. I represent a proven, reusable solution template.
/// </summary>
public class SuccessPattern
{
    public Guid PatternId { get; set; }
    public string PatternName { get; set; } = string.Empty;
    public string PatternType { get; set; } = string.Empty; // SECURITY, ARCHITECTURE, TESTING, etc.
    public string Description { get; set; } = string.Empty;
    public int SuccessCount { get; set; } = 0;
    public int FailureCount { get; set; } = 0;
    public double? ConfidenceScore { get; set; }
    public string? TemplateJson { get; set; } // JSON template for reuse
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}