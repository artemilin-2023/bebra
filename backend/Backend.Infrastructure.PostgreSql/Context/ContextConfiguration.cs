using Backend.Common.Infrastructure.Configurators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql.EntityFrameworkCore.PostgreSQL.Infrastructure;

namespace Backend.Infrastructure.PostgreSql.Context;

internal class ContextConfiguration : BaseDbContextConfigurator<AppDbContext>
{
    public ContextConfiguration(IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, loggerFactory)
    {
    }

    protected override string ConnectionStringName => "HostDatabase";

    public override void Configure(DbContextOptionsBuilder<AppDbContext> optionsBuilder, Action<NpgsqlDbContextOptionsBuilder> npgsqlOptionsAction)
    {
        optionsBuilder.UseSnakeCaseNamingConvention();

        base.Configure(optionsBuilder, npgsqlOptionsAction);
    }
}
