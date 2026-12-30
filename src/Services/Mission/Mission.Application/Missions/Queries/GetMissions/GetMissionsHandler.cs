using Mission.Application.Abstractions.Persistence;
using Mission.Application.Common.Pagination;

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

        var result = await repository.GetPagedAsync(
            page,
            pageSize,
            query.Status,
            cancellationToken);

        var items = result.Items
            .Select(MissionMapper.ToDto)
            .ToList();

        return new PagedResult<MissionDto>(
            items,
            result.Page,
            result.PageSize,
            result.TotalCount);
    }
}