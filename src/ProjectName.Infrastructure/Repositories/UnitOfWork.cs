using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using ProjectName.Domain.Common;
using ProjectName.Domain.Interfaces;
using ProjectName.Infrastructure.Data;

namespace ProjectName.Infrastructure.Repositories;

/// <summary>
/// I AM the Unit of Work Implementation. I coordinate the persistence lifecycle.
/// </summary>
/// <remarks>
/// <strong>MY ARCHITECTURE:</strong>
/// I maintain a cache of instantiated repositories (<see cref="_repositories"/>) to ensure 
/// that within a single request scope, the same repository instance is reused.
/// I hold the reference to the <see cref="CognitiveTrailDbContext"/> and trigger <c>SaveChangesAsync</c>.
/// </remarks>
public class UnitOfWork : IUnitOfWork
{
    private readonly CognitiveTrailDbContext _context;
    private readonly Hashtable _repositories;
    private bool _disposed;

    /// <summary>
    /// I initialize the Unit of Work with the scoped database context.
    /// </summary>
    public UnitOfWork(CognitiveTrailDbContext context)
    {
        _context = context;
        _repositories = new Hashtable();
    }

    /// <summary>
    /// I dynamically resolve or create the repository for the requested entity type.
    /// </summary>
    /// <remarks>
    /// If I have already created a repository for <typeparamref name="TEntity"/> in this scope, I return it.
    /// Otherwise, I instantiate a new <see cref="GenericRepository{TEntity}"/> and cache it.
    /// </remarks>
    public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
    {
        var type = typeof(TEntity).Name;

        if (!_repositories.ContainsKey(type))
        {
            var repositoryType = typeof(GenericRepository<>);
            var repositoryInstance = Activator.CreateInstance(
                repositoryType.MakeGenericType(typeof(TEntity)),
                _context);

            _repositories.Add(type, repositoryInstance);
        }

        return (IGenericRepository<TEntity>)_repositories[type]!;
    }

    /// <summary>
    /// I commit the transaction. All changes made via my repositories are persisted now.
    /// </summary>
    public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// I clean up the database context resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _context.Dispose();
            }
        }
        _disposed = true;
    }
}