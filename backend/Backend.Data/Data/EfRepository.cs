using Backend.Common.Infrastructure.Abstractions;

namespace Backend.Common.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

internal class EfRepository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    private readonly DbContext _dbContext;
    private readonly DbSet<TEntity> _dbSet;

    public EfRepository(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _dbSet = _dbContext.Set<TEntity>();
    }

    public ValueTask<TEntity?> GetByIdAsync(
        object[] keyValues,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(keyValues);

        return _dbSet.FindAsync(keyValues, cancellationToken);
    }

    public Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>>? filter,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include,
        bool asNoTracking,
        CancellationToken cancellationToken)
    {
        var query = BuildQuery(
            filter: filter,
            orderBy: null,
            include: include,
            asNoTracking: asNoTracking);

        return query.FirstOrDefaultAsync(cancellationToken);
    }

    public Task<TResult?> FirstOrDefaultAsync<TResult>(
        Expression<Func<TEntity, TResult>> selector,
        Expression<Func<TEntity, bool>>? filter,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include,
        bool asNoTracking,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(selector);

        var query = BuildQuery(
            filter: filter,
            orderBy: null,
            include: include,
            asNoTracking: asNoTracking);

        return query
            .Select(selector)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<List<TEntity>> ListAsync(
        Expression<Func<TEntity, bool>>? filter,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include,
        bool asNoTracking,
        CancellationToken cancellationToken)
    {
        var query = BuildQuery(
            filter: filter,
            orderBy: orderBy,
            include: include,
            asNoTracking: asNoTracking);

        return query.ToListAsync(cancellationToken);
    }

    public Task<List<TResult>> ListAsync<TResult>(
        Expression<Func<TEntity, TResult>> selector,
        Expression<Func<TEntity, bool>>? filter,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include,
        bool asNoTracking,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(selector);

        var query = BuildQuery(
            filter: filter,
            orderBy: orderBy,
            include: include,
            asNoTracking: asNoTracking);

        return query
            .Select(selector)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>>? filter,
        CancellationToken cancellationToken)
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();

        if (filter is not null)
            query = query.Where(filter);

        return query.AnyAsync(cancellationToken);
    }

    public Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? filter,
        CancellationToken cancellationToken)
    {
        IQueryable<TEntity> query = _dbSet.AsNoTracking();

        if (filter is not null)
            query = query.Where(filter);

        return query.CountAsync(cancellationToken);
    }

    public async Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);

        await _dbSet.AddAsync(entity, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entities);

        await _dbSet.AddRangeAsync(entities, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _dbSet.Update(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateRangeAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entities);

        _dbSet.UpdateRange(entities);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveAsync(
        TEntity entity,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _dbSet.Remove(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveRangeAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entities);

        _dbSet.RemoveRange(entities);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    protected virtual IQueryable<TEntity> BuildQuery(
        Expression<Func<TEntity, bool>>? filter,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include,
        bool asNoTracking)
    {
        IQueryable<TEntity> query = _dbSet;

        if (asNoTracking)
            query = query.AsNoTracking();

        if (include is not null)
            query = include(query);

        if (filter is not null)
            query = query.Where(filter);

        if (orderBy is not null)
            query = orderBy(query);

        return query;
    }
}