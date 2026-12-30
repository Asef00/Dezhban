using Microsoft.EntityFrameworkCore;
using Mission.Application.Abstractions.Persistence;
using Mission.Application.Common.Pagination;
using Mission.Domain.Enums;
using MissionEntity = Mission.Domain.Entities.Mission;

namespace Mission.Infrastructure.Persistence;

public sealed class MissionRepository(
    MissionDbContext dbContext) : IMissionRepository
{
    public async Task AddAsync(
        MissionEntity mission,
        CancellationToken cancellationToken)
    {
        await dbContext.Missions.AddAsync(mission, cancellationToken);
    }

    public Task<MissionEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return dbContext.Missions.FirstOrDefaultAsync(
            mission => mission.Id == id,
            cancellationToken);
    }

    public async Task<PagedResult<MissionEntity>> GetPagedAsync(
        int page,
        int pageSize,
        MissionStatus? status,
        CancellationToken cancellationToken)
    {
        IQueryable<MissionEntity> query =
            dbContext.Missions.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(mission => mission.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(mission => mission.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<MissionEntity>(
            items,
            page,
            pageSize,
            totalCount);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}