using Mission.Application.Common.Pagination;
using Mission.Domain.Enums;
using MissionEntity = Mission.Domain.Entities.Mission;

namespace Mission.Application.Abstractions.Persistence;

public interface IMissionRepository
{
    Task AddAsync(
        MissionEntity mission,
        CancellationToken cancellationToken);

    Task QueueEventAsync(object missionEvent, CancellationToken cancellationToken);

    Task<MissionEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<PagedResult<MissionEntity>> GetPagedAsync(
        int page,
        int pageSize,
        MissionStatus? status,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
