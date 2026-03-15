namespace Backend.Common.Infrastructure.Abstractions;

using System.Linq.Expressions;

public interface IRepository<TEntity>
    where TEntity : class
{
    ValueTask<TEntity?> GetByIdAsync(
        object[] keyValues,
        CancellationToken cancellationToken);

    Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>>? filter,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include,
        bool asNoTracking,
        CancellationToken cancellationToken);

    Task<TResult?> FirstOrDefaultAsync<TResult>(
        Expression<Func<TEntity, TResult>> selector,
        Expression<Func<TEntity, bool>>? filter,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include,
        bool asNoTracking,
        CancellationToken cancellationToken);

    Task<List<TEntity>> ListAsync(
        Expression<Func<TEntity, bool>>? filter,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include,
        bool asNoTracking,
        CancellationToken cancellationToken);

    Task<List<TResult>> ListAsync<TResult>(
        Expression<Func<TEntity, TResult>> selector,
        Expression<Func<TEntity, bool>>? filter,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy,
        Func<IQueryable<TEntity>, IQueryable<TEntity>>? include,
        bool asNoTracking,
        CancellationToken cancellationToken);

    Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>>? filter,
        CancellationToken cancellationToken);

    Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? filter,
        CancellationToken cancellationToken);

    Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken);

    Task AddRangeAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        TEntity entity,
        CancellationToken cancellationToken);

    Task UpdateRangeAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken);

    Task RemoveAsync(
        TEntity entity,
        CancellationToken cancellationToken);

    Task RemoveRangeAsync(
        IEnumerable<TEntity> entities,
        CancellationToken cancellationToken);
}
