using BgSoftLabs.Simula.Domain.Interfaces;
using BgSoftLabs.Simula.Infrastructure.Cache;
using BgSoftLabs.Simula.Infrastructure.Data;
using BgSoftLabs.Simula.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace BgSoftLabs.Simula.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<SimulaDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Postgres")));

        var redisConnection = configuration.GetConnectionString("Redis")
            ?? throw new InvalidOperationException("Redis connection string is missing.");

        services.AddSingleton<IConnectionMultiplexer>(
            ConnectionMultiplexer.Connect(redisConnection));

        services.AddScoped<IApiClientRepository, ApiClientRepository>();
        services.AddScoped<IRequestLogRepository, RequestLogRepository>();
        services.AddSingleton<ICacheService, RedisCacheService>();

        return services;
    }
}
