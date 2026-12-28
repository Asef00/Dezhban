
using Mission.Domain.Enums;
using Mission.Domain.Exceptions;

namespace Mission.Domain.Entities;

public sealed class Mission
{
    public Guid Id { get; private set; }

    public string Title { get; private set; } = null!;

    public string? Description { get; private set; }

    public string Destination { get; private set; } = null!;

    public DateTimeOffset StartDate { get; private set; }

    public DateTimeOffset EndDate { get; private set; }

    public MissionStatus Status { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset UpdatedAt { get; private set; }

    // Required by EF Core
    private Mission()
    {
    }

    public static Mission Create(
        string title,
        string? description,
        string destination,
        DateTimeOffset startDate,
        DateTimeOffset endDate,
        DateTimeOffset createdAt)
    {
        ValidateDetails(title, destination, startDate, endDate);

        return new Mission
        {
            Id = Guid.NewGuid(),
            Title = title.Trim(),
            Description = description?.Trim(),
            Destination = destination.Trim(),
            StartDate = startDate,
            EndDate = endDate,
            Status = MissionStatus.Draft,
            CreatedAt = createdAt,
            UpdatedAt = createdAt
        };
    }

    public void UpdateDetails(
        string title,
        string? description,
        string destination,
        DateTimeOffset startDate,
        DateTimeOffset endDate,
        DateTimeOffset updatedAt)
    {
        if (Status is MissionStatus.Completed or MissionStatus.Cancelled)
        {
            throw new DomainException(
                "Completed or cancelled missions cannot be updated.");
        }

        ValidateDetails(title, destination, startDate, endDate);

        Title = title.Trim();
        Description = description?.Trim();
        Destination = destination.Trim();
        StartDate = startDate;
        EndDate = endDate;
        UpdatedAt = updatedAt;
    }

    public void ChangeStatus(
        MissionStatus newStatus,
        DateTimeOffset updatedAt)
    {
        if (!IsValidTransition(Status, newStatus))
        {
            throw new DomainException(
                $"Cannot change mission status from {Status} to {newStatus}.");
        }

        Status = newStatus;
        UpdatedAt = updatedAt;
    }

    private static void ValidateDetails(
        string title,
        string destination,
        DateTimeOffset startDate,
        DateTimeOffset endDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Mission title is required.");

        if (title.Trim().Length > 200)
            throw new DomainException("Mission title cannot exceed 200 characters.");

        if (string.IsNullOrWhiteSpace(destination))
            throw new DomainException("Mission destination is required.");

        if (startDate > endDate)
            throw new DomainException("Start date cannot be after end date.");
    }

    private static bool IsValidTransition(
        MissionStatus current,
        MissionStatus next)
    {
        return current switch
        {
            MissionStatus.Draft =>
                next == MissionStatus.Pending,

            MissionStatus.Pending =>
                next is MissionStatus.Approved or MissionStatus.Cancelled,

            MissionStatus.Approved =>
                next is MissionStatus.InProgress or MissionStatus.Cancelled,

            MissionStatus.InProgress =>
                next is MissionStatus.Completed or MissionStatus.Cancelled,

            _ => false
        };
    }
}
