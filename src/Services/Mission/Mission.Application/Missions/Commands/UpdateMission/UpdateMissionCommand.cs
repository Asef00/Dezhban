namespace Mission.Application.Missions.Commands.UpdateMission;

public sealed record UpdateMissionCommand(
    Guid Id,
    string Title,
    string? Description,
    string Destination,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate
);