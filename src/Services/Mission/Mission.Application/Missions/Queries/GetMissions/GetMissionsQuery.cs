using Mission.Domain.Enums;

namespace Mission.Application.Missions.Queries.GetMissions;

public sealed record GetMissionsQuery(
    int Page = 1,
    int PageSize = 10,
    MissionStatus? Status = null
);