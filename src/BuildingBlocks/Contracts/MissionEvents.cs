namespace BuildingBlocks.Contracts;

public abstract record MissionEvent(Guid EventId, Guid MissionId, DateTimeOffset OccurredAt);
public sealed record MissionCreatedV1(Guid EventId, Guid MissionId, string Title, string Destination, DateTimeOffset OccurredAt) : MissionEvent(EventId, MissionId, OccurredAt);
public sealed record MissionUpdatedV1(Guid EventId, Guid MissionId, string Title, string Destination, DateTimeOffset OccurredAt) : MissionEvent(EventId, MissionId, OccurredAt);
public sealed record MissionStatusChangedV1(Guid EventId, Guid MissionId, string Status, DateTimeOffset OccurredAt) : MissionEvent(EventId, MissionId, OccurredAt);
