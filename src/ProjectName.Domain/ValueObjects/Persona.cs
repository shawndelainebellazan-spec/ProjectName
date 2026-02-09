namespace ProjectName.Domain.ValueObjects;

/// <summary>
/// Represents the cognitive identity and characteristics of an Agent.
/// This is a Value Object, defining immutable attributes of a self-sovereign Agent.
/// </summary>
/// <param name="Identity">The Agent's "I AM" statement or primary purpose.</param>
/// <param name="Role">The formal role in the PMCR-O cycle (e.g., Planner Agent).</param>
/// <param name="Expertise">The technical domain or specialized knowledge of the Agent.</param>
/// <param name="Tone">The communicative style of the Agent (e.g., authoritative, concise).</param>
/// <param name="Worldview">The core philosophical constraints (e.g., Clean Architecture, DRY Code).</param>
public record Persona(
    string Identity,
    string Role,
    string Expertise,
    string Tone,
    string Worldview
);