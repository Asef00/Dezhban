using Microsoft.Extensions.DependencyInjection;
using Mission.Application.Missions.Commands.CreateMission;

namespace Mission.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CreateMissionHandler>();

        return services;
    }
}