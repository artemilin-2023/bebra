using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace Backend.Common.Infrastructure.Abstractions
{
    /// <summary>
    /// Конфигуратор контекста базы данных.
    /// </summary>
    public interface IDbContextOptionsConfigurator<TContext>
        where TContext : DbContext
    {
        /// <summary>
        /// Настраивает контекст.
        /// </summary>
        void Configure(DbContextOptionsBuilder<TContext> options);

        /// <summary>
        /// Настраивает контекст с дополнительными опциями Npgsql. По умолчанию вызывает первую перегрузку Configure.
        /// </summary>
        void Configure(
            DbContextOptionsBuilder<TContext> optionsBuilder,
            Action<NpgsqlDbContextOptionsBuilder> npgsqlOptionsAction)
        {
            Configure(optionsBuilder);
        }
    }
}
