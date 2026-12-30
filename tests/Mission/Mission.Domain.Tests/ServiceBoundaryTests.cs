using Microsoft.EntityFrameworkCore;
using Notification.Api;
using Personnel.Api;
using Xunit;

namespace Mission.Domain.Tests;

public sealed class ServiceBoundaryTests
{
    [Fact]
    public void Personnel_assignment_model_prevents_duplicate_person_mission_pairs()
    {
        var options = new DbContextOptionsBuilder<PersonnelDb>()
            .UseNpgsql("Host=localhost;Database=metadata_only;Username=postgres;Password=postgres")
            .Options;
        using var db = new PersonnelDb(options);
        var assignment = db.Model.FindEntityType(typeof(MissionAssignment))!;
        Assert.Contains(assignment.GetIndexes(), index => index.IsUnique && index.Properties.Select(property => property.Name).SequenceEqual(["PersonnelId", "MissionId"]));
    }

    [Fact]
    public void Notification_factory_formats_and_keeps_mission_event_identity()
    {
        var eventId = Guid.NewGuid();
        var missionId = Guid.NewGuid();
        var occurredAt = DateTimeOffset.UtcNow;
        var payload = $$"""{"eventId":"{{eventId}}","missionId":"{{missionId}}","title":"Field visit","destination":"West","occurredAt":"{{occurredAt:O}}"}""";

        var notification = MissionNotificationFactory.FromJson("MissionCreatedV1", payload);

        Assert.Equal(eventId, notification.EventId);
        Assert.Equal(missionId, notification.MissionId);
        Assert.Equal("Mission created: Field visit", notification.Message);
        Assert.Equal(occurredAt, notification.OccurredAt);
    }
}
