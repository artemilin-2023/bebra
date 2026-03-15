using Backend.Common.Infrastructure.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace Backend.Common.Infrastructure.Configurators
{
    /// <summary>
    /// Базовый конфигуратор PostgreSQL DbContext с пулом подключений и NpgsqlDataSource.
    /// </summary>
    public abstract class BaseDbContextConfigurator<TDbContext> : IDbContextOptionsConfigurator<TDbContext>
        where TDbContext : DbContext
    {
        private readonly IConfiguration _configuration;
        private readonly ILoggerFactory _loggerFactory;
        private NpgsqlDataSource? _dataSource;
        private readonly object _dataSourceLock = new();

        /// <summary>
        /// Создаёт экземпляр конфигуратора.
        /// </summary>
        protected BaseDbContextConfigurator(IConfiguration configuration, ILoggerFactory loggerFactory)
        {
            _configuration = configuration;
            _loggerFactory = loggerFactory;
        }

        /// <summary>
        /// Имя строки подключения в конфигурации.
        /// </summary>
        protected abstract string ConnectionStringName { get; }

        /// <summary>
        /// Включить логирование чувствительных данных (только для разработки).
        /// </summary>
        protected virtual bool EnableSensitiveDataLogging => false;

        /// <summary>
        /// Включить детальные ошибки (только для разработки).
        /// </summary>
        protected virtual bool EnableDetailedErrors => false;

        /// <summary>
        /// Размер пакета команд (по умолчанию 128).
        /// </summary>
        protected virtual int CommandBatchSize => 128;

        /// <inheritdoc />
        public void Configure(DbContextOptionsBuilder<TDbContext> optionsBuilder)
        {
            Configure(optionsBuilder, _ => { });
        }

        /// <inheritdoc />
        public virtual void Configure(
            DbContextOptionsBuilder<TDbContext> optionsBuilder,
            Action<NpgsqlDbContextOptionsBuilder> npgsqlOptionsAction)
        {
            var dataSource = GetOrCreateDataSource();

            optionsBuilder
                .UseLoggerFactory(_loggerFactory)
                .UseNpgsql(dataSource, npgsqlOptions =>
                {
                    npgsqlOptions.CommandTimeout(30);
                    npgsqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 3,
                        maxRetryDelay: TimeSpan.FromSeconds(5),
                        errorCodesToAdd: null);
                    npgsqlOptions.MaxBatchSize(CommandBatchSize);
                    npgsqlOptionsAction(npgsqlOptions);
                });

            if (EnableSensitiveDataLogging)
            {
                optionsBuilder.EnableSensitiveDataLogging();
            }

            if (EnableDetailedErrors)
            {
                optionsBuilder.EnableDetailedErrors();
            }
        }

        private NpgsqlDataSource GetOrCreateDataSource()
        {
            if (_dataSource is not null)
            {
                return _dataSource;
            }

            lock (_dataSourceLock)
            {
                if (_dataSource is not null)
                {
                    return _dataSource;
                }

                var connectionString = _configuration.GetConnectionString(ConnectionStringName)
                    ?? throw new InvalidOperationException(
                        $"Строка подключения '{ConnectionStringName}' не найдена.");

                var builder = new NpgsqlDataSourceBuilder(connectionString);
                ConfigureDataSource(builder);
                _dataSource = builder.Build();
                return _dataSource;
            }
        }

        /// <summary>
        /// Дополнительная настройка NpgsqlDataSource (enum, type handlers). Переопределить в наследниках при необходимости.
        /// </summary>
        protected virtual void ConfigureDataSource(NpgsqlDataSourceBuilder builder)
        {
        }
    }
}
