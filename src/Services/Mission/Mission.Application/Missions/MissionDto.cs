using Mission.Domain.Enums;

namespace Mission.Application.Missions;

public sealed record MissionDto(
    Guid Id,
    string Title,
    string? Description,
    string Destination,
    DateTimeOffset StartDate,
    DateTimeOffset EndDate,
    MissionStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);