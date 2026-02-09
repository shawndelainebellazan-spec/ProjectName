namespace ProjectName.Domain.Entities;

/// <summary>
/// Represents the base entity for all Sovereign Agents within the system.
/// Adheres to the principle that every self-contained unit of logic is an Agent.
/// </summary>
/// <remarks>
/// Implemented as an immutable record to align with Clean Architecture principles 
/// where modification is restricted to the Application layer (Rule 2).
/// </remarks>
public record Agent
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Agent"/> record.
    /// A unique identifier is generated automatically upon creation.
    /// </summary>
    public Agent()
    {
        Id = Guid.NewGuid().ToString();
    }

    /// <summary>
    /// Gets the globally unique identifier for this Agent instance.
    /// </summary>
    public string Id { get; init; }
}