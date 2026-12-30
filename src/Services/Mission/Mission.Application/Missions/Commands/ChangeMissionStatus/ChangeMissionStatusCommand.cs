using Mission.Domain.Enums;

namespace Mission.Application.Missions.Commands.ChangeMissionStatus;

public sealed record ChangeMissionStatusCommand(
    Guid Id,
    MissionStatus NewStatus
);