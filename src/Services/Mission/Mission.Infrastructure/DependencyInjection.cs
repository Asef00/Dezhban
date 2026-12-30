using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Mission.Application.Abstractions.Persistence;
using Mission.Application.Abstractions.Time;
using Mission.Infrastructure.Persistence;
using Mission.Infrastructure.Messaging;

namespace Mission.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("MissionDatabase")
            ?? throw new InvalidOperationException(
                "MissionDatabase connection string is missing.");

        services.AddDbContext<MissionDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IMissionRepository, MissionRepository>();
        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
        services.AddHostedService<RabbitMqOutboxPublisher>();

        return services;
    }
}
