using Mission.Application.Abstractions.Persistence;
using Mission.Application.Common.Pagination;
using Mission.Application.Missions;
using Mission.Domain.Enums;

namespace Mission.Application.Missions.Queries.GetMissions;

public sealed class GetMissionsHandler(
    IMissionRepository repository)
{
    public async Task<PagedResult<MissionDto>> Handle(
        GetMissionsQuery query,
        CancellationToken cancellationToken)
    {
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var missions = await repository.GetAllAsync(cancellationToken);

        var filteredMissions = query.Status is null
            ? missions
            : missions.Where(m => m.Status == query.Status);

        var totalCount = filteredMissions.Count();

        var items = filteredMissions
            .OrderByDescending(m => m.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MissionMapper.ToDto)
            .ToList();

        return new PagedResult<MissionDto>(
            items,
            page,
            pageSize,
            totalCount);
    }
}