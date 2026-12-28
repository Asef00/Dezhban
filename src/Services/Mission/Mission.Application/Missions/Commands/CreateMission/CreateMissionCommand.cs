namespace Mission.Application.Missions.Commands.CreateMission;

public sealed record CreateMissionCommand(
    string Title,
    string? Description,
    string Destination,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate
);