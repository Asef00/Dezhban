using Mission.Domain.Entities;
using Mission.Domain.Enums;
using Mission.Domain.Exceptions;
using Xunit;
using MissionEntity = Mission.Domain.Entities.Mission;

namespace Mission.Domain.Tests;

public sealed class MissionTests
{
    [Fact]
    public void Create_rejects_start_date_after_end_date()
    {
        var now = DateTimeOffset.UtcNow;
        Assert.Throws<DomainException>(() => MissionEntity.Create("Title", null, "North", now.AddDays(2), now, now));
    }

    [Fact]
    public void Status_transition_allows_pending_to_approved()
    {
        var now = DateTimeOffset.UtcNow;
        var mission = MissionEntity.Create("Title", null, "North", now, now.AddDays(1), now);
        mission.ChangeStatus(MissionStatus.Pending, now.AddMinutes(1));
        mission.ChangeStatus(MissionStatus.Approved, now.AddMinutes(2));
        Assert.Equal(MissionStatus.Approved, mission.Status);
    }

    [Fact]
    public void Status_transition_rejects_draft_to_completed()
    {
        var now = DateTimeOffset.UtcNow;
        var mission = MissionEntity.Create("Title", null, "North", now, now.AddDays(1), now);
        Assert.Throws<DomainException>(() => mission.ChangeStatus(MissionStatus.Completed, now.AddMinutes(1)));
    }

    [Fact]
    public void Completed_mission_cannot_be_updated()
    {
        var now = DateTimeOffset.UtcNow;
        var mission = MissionEntity.Create("Title", null, "North", now, now.AddDays(1), now);
        mission.ChangeStatus(MissionStatus.Pending, now);
        mission.ChangeStatus(MissionStatus.Approved, now);
        mission.ChangeStatus(MissionStatus.InProgress, now);
        mission.ChangeStatus(MissionStatus.Completed, now);
        Assert.Throws<DomainException>(() => mission.UpdateDetails("Changed", null, "South", now, now.AddDays(1), now));
    }
}
