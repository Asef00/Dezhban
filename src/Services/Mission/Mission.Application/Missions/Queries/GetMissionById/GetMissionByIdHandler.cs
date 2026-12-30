using Mission.Application.Abstractions.Persistence;
using Mission.Application.Missions;

namespace Mission.Application.Missions.Queries.GetMissionById;

public sealed class GetMissionByIdHandler(
    IMissionRepository repository)
{
    public async Task<MissionDto?> Handle(
        GetMissionByIdQuery query,
        CancellationToken cancellationToken)
    {
        var mission = await repository.GetByIdAsync(
            query.Id,
            cancellationToken);

        return mission is null
            ? null
            : MissionMapper.ToDto(mission);
    }
}