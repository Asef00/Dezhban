using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using MissionEntity = Mission.Domain.Entities.Mission;

namespace Mission.Infrastructure.Persistence;

public sealed class MissionDbContext(
    DbContextOptions<MissionDbContext> options)
    : DbContext(options)
{
    public DbSet<MissionEntity> Missions => Set<MissionEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(MissionDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}