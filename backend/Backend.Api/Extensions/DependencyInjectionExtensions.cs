using Backend.Application.Extensions;
using Backend.Infrastructure.PostgreSql.Extensions;

namespace Backend.Api.Extensions;

public static class DependencyInjectionExtensions
{
    public static IServiceCollection AddHostDependenies(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddControllers();
        services.AddCors(options =>
        {
            options.AddPolicy("dev", p => p
                .WithOrigins("http://localhost:3000")
                .AllowAnyHeader()
                .AllowAnyMethod());
        });

        services.AddApplication()
            .AddInfrasturcture();

        return services;
    }
}
