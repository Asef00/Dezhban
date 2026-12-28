using MissionEntity = Mission.Domain.Entities.Mission;

namespace Mission.Application.Abstractions.Persistence;

public interface IMissionRepository
{
    Task AddAsync(MissionEntity mission, CancellationToken cancellationToken);
    Task<MissionEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<MissionEntity>> GetAllAsync(CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}