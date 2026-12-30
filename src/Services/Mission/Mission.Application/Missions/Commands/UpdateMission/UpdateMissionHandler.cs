using Mission.Application.Abstractions.Persistence;
using Mission.Application.Abstractions.Time;
using Mission.Application.Missions;
using Mission.Domain.Exceptions;

namespace Mission.Application.Missions.Commands.UpdateMission;

public sealed class UpdateMissionHandler(
    IMissionRepository repository,
    IDateTimeProvider dateTimeProvider)
{
    public async Task<MissionDto> Handle(
        UpdateMissionCommand command,
        CancellationToken cancellationToken)
    {
        var mission = await repository.GetByIdAsync(
            command.Id,
            cancellationToken);

        if (mission is null)
        {
            throw new DomainException("Mission not found.");
        }

        mission.UpdateDetails(
            command.Title,
            command.Description,
            command.Destination,
            command.StartDate,
            command.EndDate,
            dateTimeProvider.UtcNow);

        await repository.SaveChangesAsync(cancellationToken);

        return MissionMapper.ToDto(mission);
    }
}