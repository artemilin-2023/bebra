using Backend.Common.Infrastructure.Extensions;
using Backend.Infrastructure.PostgreSql.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Backend.Infrastructure.PostgreSql.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddInfrasturcture(this IServiceCollection services)
    {
        services.AddDataAccess<AppDbContext, ContextConfiguration>();

        return services;
    }
}
