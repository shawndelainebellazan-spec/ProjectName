using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectName.Domain.Common;
using ProjectName.Domain.Interfaces;
using ProjectName.Infrastructure.Data;

namespace ProjectName.Infrastructure.Repositories;

/// <summary>
/// I AM the EF Core Repository. I am the concrete implementation of the data contract.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
/// <remarks>
/// <strong>MY MECHANICS:</strong>
/// I utilize the <see cref="DbContext"/> set to perform CRUD operations directly against the database.
/// I am instantiated automatically by the <see cref="UnitOfWork"/>.
/// </remarks>
public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly CognitiveTrailDbContext _context;
    protected readonly DbSet<T> _dbSet;

    /// <summary>
    /// I initialize the repository with the shared database context.
    /// </summary>
    public GenericRepository(CognitiveTrailDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    /// <inheritdoc />
    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    /// <inheritdoc />
    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
    {
        return await _dbSet.Where(predicate).ToListAsync();
    }

    /// <inheritdoc />
    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    /// <inheritdoc />
    public void Update(T entity)
    {
        _dbSet.Attach(entity);
        _context.Entry(entity).State = EntityState.Modified;

        // I ensure the UpdatedAt timestamp is refreshed
        entity.UpdatedAt = DateTime.UtcNow;
    }

    /// <inheritdoc />
    public void Delete(T entity)
    {
        if (_context.Entry(entity).State == EntityState.Detached)
        {
            _dbSet.Attach(entity);
        }
        _dbSet.Remove(entity);
    }
}