using MissionEntity = Mission.Domain.Entities.Mission;

namespace Mission.Application.Missions;

public static class MissionMapper
{
    public static MissionDto ToDto(MissionEntity mission)
    {
        return new MissionDto(
            mission.Id,
            mission.Title,
            mission.Description,
            mission.Destination,
            mission.StartDate,
            mission.EndDate,
            mission.Status,
            mission.CreatedAt,
            mission.UpdatedAt);
    }
}