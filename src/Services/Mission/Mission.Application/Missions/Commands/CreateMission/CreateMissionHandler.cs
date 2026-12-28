using Mission.Application.Abstractions.Persistence;
using Mission.Application.Abstractions.Time;
using Mission.Application.Missions;
using MissionEntity = Mission.Domain.Entities.Mission;

namespace Mission.Application.Missions.Commands.CreateMission;

public sealed class CreateMissionHandler(
    IMissionRepository repository,
    IDateTimeProvider dateTimeProvider)
{
    public async Task<MissionDto> Handle(
        CreateMissionCommand command,
        CancellationToken cancellationToken)
    {
        var mission = MissionEntity.Create(
            command.Title,
            command.Description,
            command.Destination,
            command.StartDate,
            command.EndDate,
            dateTimeProvider.UtcNow);

        await repository.AddAsync(mission, cancellationToken);

        await repository.SaveChangesAsync(cancellationToken);

        return MissionMapper.ToDto(mission);
    }
}