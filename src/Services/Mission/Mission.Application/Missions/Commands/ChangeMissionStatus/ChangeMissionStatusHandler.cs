using Mission.Application.Abstractions.Persistence;
using Mission.Application.Abstractions.Time;
using Mission.Application.Common.Exceptions;

using BuildingBlocks.Contracts;

namespace Mission.Application.Missions.Commands.ChangeMissionStatus;

public sealed class ChangeMissionStatusHandler(
    IMissionRepository repository,
    IDateTimeProvider dateTimeProvider)
{
    public async Task<MissionDto> Handle(
        ChangeMissionStatusCommand command,
        CancellationToken cancellationToken)
    {
        var mission = await repository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (mission is null)
        {
            throw new NotFoundException("Mission not found.");
        }

        mission.ChangeStatus(
            command.NewStatus,
            dateTimeProvider.UtcNow);
        await repository.QueueEventAsync(new MissionStatusChangedV1(Guid.NewGuid(), mission.Id, mission.Status.ToString(), dateTimeProvider.UtcNow), cancellationToken);

        await repository.SaveChangesAsync(cancellationToken);

        return MissionMapper.ToDto(mission);
    }
}
