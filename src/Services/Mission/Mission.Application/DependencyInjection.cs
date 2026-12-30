using Microsoft.Extensions.DependencyInjection;
using Mission.Application.Missions.Commands.CreateMission;
using Mission.Application.Missions.Commands.UpdateMission;
using Mission.Application.Missions.Commands.ChangeMissionStatus;
using Mission.Application.Missions.Queries.GetMissionById;
using Mission.Application.Missions.Queries.GetMissions;

namespace Mission.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<CreateMissionHandler>();
        services.AddScoped<UpdateMissionHandler>();
        services.AddScoped<ChangeMissionStatusHandler>();
        services.AddScoped<GetMissionByIdHandler>();
        services.AddScoped<GetMissionsHandler>();

        return services;
    }
}