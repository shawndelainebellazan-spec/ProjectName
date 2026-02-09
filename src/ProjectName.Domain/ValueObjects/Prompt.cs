using System.Collections.Generic;

namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// Encapsulates a complete task request, including the high-level goal, decomposition, 
/// constraints, and the governing Agent persona.
/// </summary>
/// <remarks>
/// This Value Object serves as the central input/output model for inter-agent communication.
/// </remarks>
/// <param name="Goal">The single, high-level objective for the current cycle step.</param>
/// <param name="SubGoals">Specific, actionable steps derived from the main goal.</param>
/// <param name="SuccessCriteria">Measurable criteria used for validation and reflection.</param>
/// <param name="Rules">Non-negotiable system rules or constraints governing execution (e.g., Generic Repository).</param>
/// <param name="ForbiddenActions">Explicit list of operations the Agent must not perform.</param>
/// <param name="Persona">The governing identity context for the execution of this prompt.</param>
public record Prompt(
    string Goal,
    IReadOnlyList<string> SubGoals,
    IReadOnlyList<string> SuccessCriteria,
    IReadOnlyList<string> Rules,
    IReadOnlyList<string> ForbiddenActions,
    Persona Persona
);