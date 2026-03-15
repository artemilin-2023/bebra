using Backend.Common.Infrastructure.Abstractions;

namespace Backend.Common.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using System.Data;

/// <summary>
/// Базовая реализация <see cref="ITransactionalExecutor"/> для <see cref="DbContext"/>.
/// </summary>
/// <typeparam name="TContext">Тип контекста базы данных.</typeparam>
public class TransactionalExecutor<TContext> : ITransactionalExecutor
    where TContext : DbContext
{
    private readonly TContext _context;

    public TransactionalExecutor(TContext context)
    {
        _context = context;
    }

    /// <inheritdoc/>
    public async Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, IsolationLevel isolationLevel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action, nameof(action));

        var strategy = _context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database
                .BeginTransactionAsync(
                    isolationLevel, 
                    cancellationToken
                );


            await action(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        });
    }

    public async Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        IsolationLevel isolationLevel,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(action, nameof(action));

        var strategy = _context.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database
                .BeginTransactionAsync(
                    isolationLevel,
                    cancellationToken
                );

            var result = await action(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return result;
        });
    }
}
