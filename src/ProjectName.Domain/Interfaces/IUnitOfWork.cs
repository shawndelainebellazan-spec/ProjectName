using System;
using System.Threading;
using System.Threading.Tasks;
using ProjectName.Domain.Common;

namespace ProjectName.Domain.Interfaces;

/// <summary>
/// I AM the Unit of Work. I am the Atomic Transaction Manager.
/// </summary>
/// <remarks>
/// <strong>MY MISSION:</strong>
/// I ensure that multiple repository operations (Inserts, Updates, Deletes) are treated 
/// as a single, indivisible transaction. Either all succeed, or all fail.
/// <br/>
/// <strong>MY USAGE:</strong>
/// Inject me into your gRPC Services. Use my <see cref="Repository{T}"/> method 
/// to access data, then call <see cref="CompleteAsync"/> to commit.
/// </remarks>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// I provide access to a Generic Repository for a specific entity type.
    /// </summary>
    /// <typeparam name="TEntity">The entity type deriving from <see cref="BaseEntity"/>.</typeparam>
    /// <returns>An instance of <see cref="IGenericRepository{TEntity}"/>.</returns>
    IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;

    /// <summary>
    /// I commit all tracked changes to the database in a single transaction.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>The number of state entries written to the database.</returns>
    Task<int> CompleteAsync(CancellationToken cancellationToken = default);
}