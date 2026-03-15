using Backend.Common.Infrastructure.Abstractions;
using Backend.Common.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace Backend.Common.Infrastructure.Extensions
{
    /// <summary>
    /// Регистрация доступа к PostgreSQL с пулом контекстов и NpgsqlDataSource.
    /// </summary>
    public static class DependencyInjectionExtensions
    {
        /// <summary>
        /// Размер пула DbContext по умолчанию.
        /// </summary>
        public const int DefaultPoolSize = 128;

        /// <summary>
        /// Регистрирует доступ к данным PostgreSQL с пулом по умолчанию.
        /// </summary>
        public static IServiceCollection AddDataAccess<TDbContext, TDbContextConfigurator>(this IServiceCollection services)
            where TDbContext : DbContext
            where TDbContextConfigurator : class, IDbContextOptionsConfigurator<TDbContext>
        {
            return services.AddDataAccess<TDbContext, TDbContextConfigurator>(DefaultPoolSize, _ => { });
        }

        /// <summary>
        /// Регистрирует доступ к данным с заданным размером пула.
        /// </summary>
        public static IServiceCollection AddDataAccess<TDbContext, TDbContextConfigurator>(
            this IServiceCollection services,
            int poolSize)
            where TDbContext : DbContext
            where TDbContextConfigurator : class, IDbContextOptionsConfigurator<TDbContext>
        {
            return services.AddDataAccess<TDbContext, TDbContextConfigurator>(poolSize, _ => { });
        }

        /// <summary>
        /// Регистрирует доступ к данным с дополнительными опциями Npgsql.
        /// </summary>
        public static IServiceCollection AddDataAccess<TDbContext, TDbContextConfigurator>(
            this IServiceCollection services,
            Action<NpgsqlDbContextOptionsBuilder> npgsqlOptionsAction)
            where TDbContext : DbContext
            where TDbContextConfigurator : class, IDbContextOptionsConfigurator<TDbContext>
        {
            return services.AddDataAccess<TDbContext, TDbContextConfigurator>(DefaultPoolSize, npgsqlOptionsAction);
        }

        /// <summary>
        /// Регистрирует доступ к данным с полной конфигурацией (размер пула и опции Npgsql).
        /// </summary>
        public static IServiceCollection AddDataAccess<TDbContext, TDbContextConfigurator>(
            this IServiceCollection services,
            int poolSize,
            Action<NpgsqlDbContextOptionsBuilder> npgsqlOptionsAction)
            where TDbContext : DbContext
            where TDbContextConfigurator : class, IDbContextOptionsConfigurator<TDbContext>
        {
            services.AddSingleton<IDbContextOptionsConfigurator<TDbContext>, TDbContextConfigurator>();

            services.AddDbContextPool<TDbContext>(
                (serviceProvider, optionsBuilder) =>
                {
                    var configurator = serviceProvider.GetRequiredService<IDbContextOptionsConfigurator<TDbContext>>();
                    configurator.Configure((DbContextOptionsBuilder<TDbContext>)optionsBuilder, npgsqlOptionsAction);
                },
                poolSize);

            services.AddScoped<DbContext>(sp => sp.GetRequiredService<TDbContext>());
            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
            services.AddScoped<ITransactionalExecutor, TransactionalExecutor<TDbContext>>();

            return services;
        }

        /// <summary>
        /// Вызывает конфигуратор контекста (для тестов).
        /// </summary>
        internal static void Configure<TDbContext>(IServiceProvider serviceProvider, DbContextOptionsBuilder optionsBuilder)
            where TDbContext : DbContext
        {
            var configurator = serviceProvider.GetRequiredService<IDbContextOptionsConfigurator<TDbContext>>();
            configurator.Configure((DbContextOptionsBuilder<TDbContext>)optionsBuilder);
        }
    }
}
