using System;
using System.ComponentModel.DataAnnotations;

namespace ProjectName.Domain.Common;

/// <summary>
/// I AM the Abstract Foundation. I am the DNA shared by all persisted entities in the system.
/// </summary>
/// <remarks>
/// <strong>MY PURPOSE:</strong>
/// I enforce consistency. Every domain model that inherits from me automatically gains 
/// identity, temporal tracking (Creation/Modification), and concurrency support.
/// <br/>
/// <strong>MY RULES:</strong>
/// 1. I cannot be instantiated directly (abstract).
/// 2. I ensure every entity has a Guid <see cref="Id"/>.
/// </remarks>
public abstract class BaseEntity
{
    /// <summary>
    /// I am the Primary Key. I uniquely identify this entity instance in the universe.
    /// </summary>
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// I am the Creation Timestamp. I record the exact moment this entity came into existence (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// I am the Last Modified Timestamp. I update whenever the entity's state changes.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// I am the Concurrency Stamp. I prevent race conditions when multiple agents attempt to modify me simultaneously.
    /// </summary>
    [Timestamp]
    public byte[]? RowVersion { get; set; }
}