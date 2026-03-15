using System.Data;

namespace Backend.Common.Infrastructure.Abstractions;


/// <summary>
/// Интерфейс для выполнения операций в транзакции с заданным уровнем изоляции.
/// </summary>
public interface ITransactionalExecutor
{
    /// <summary>
    /// Выполняет указанное действие внутри транзакции с заданным уровнем изоляции.
    /// </summary>
    /// <param name="action">Асинхронное действие, выполняемое внутри транзакции.</param>
    /// <param name="isolationLevel">Уровень изоляции транзакции.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task ExecuteInTransactionAsync(Func<CancellationToken, Task> action, IsolationLevel isolationLevel, CancellationToken cancellationToken = default);

    /// <summary>
    /// Выполняет указанное действие внутри транзакции с заданным уровнем изоляции и возвращает результат выполения операции.
    /// </summary>
    /// <param name="action">Асинхронное действие, выполняемое внутри транзакции с возвратом результата.</param>
    /// <param name="isolationLevel">Уровень изоляции транзакции.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task<TResult> ExecuteInTransactionAsync<TResult>(Func<CancellationToken, Task<TResult>> action, IsolationLevel isolationLevel, CancellationToken cancellationToken);
}

