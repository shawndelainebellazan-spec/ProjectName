using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ProjectName.Domain.Common;

namespace ProjectName.Domain.Interfaces;

/// <summary>
/// I AM the Repository Contract. I define the standard set of actions for data manipulation.
/// </summary>
/// <typeparam name="T">The specific type of <see cref="BaseEntity"/> I manage.</typeparam>
/// <remarks>
/// <strong>MY IDENTITY:</strong>
/// I am an abstraction layer. I hide the gritty details of SQL or storage mechanics 
/// from the Domain and Application layers.
/// </remarks>
public interface IGenericRepository<T> where T : BaseEntity
{
    /// <summary>
    /// I retrieve a single entity by its unique identifier.
    /// </summary>
    /// <param name="id">The Guid of the entity.</param>
    /// <returns>The entity if found; otherwise null.</returns>
    Task<T?> GetByIdAsync(Guid id);

    /// <summary>
    /// I retrieve all entities of this type.
    /// </summary>
    /// <returns>A read-only list of all records.</returns>
    Task<IReadOnlyList<T>> GetAllAsync();

    /// <summary>
    /// I find entities that match a specific predicate expression.
    /// </summary>
    /// <param name="predicate">The condition to filter by.</param>
    /// <returns>A filtered list of entities.</returns>
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    /// <summary>
    /// I mark a new entity to be added to the store.
    /// </summary>
    /// <param name="entity">The new entity instance.</param>
    Task AddAsync(T entity);

    /// <summary>
    /// I mark an existing entity as modified.
    /// </summary>
    /// <param name="entity">The updated entity instance.</param>
    void Update(T entity);

    /// <summary>
    /// I mark an entity for deletion from the store.
    /// </summary>
    /// <param name="entity">The entity to remove.</param>
    void Delete(T entity);
}