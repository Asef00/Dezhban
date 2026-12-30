using Microsoft.EntityFrameworkCore;
using MissionEntity = Mission.Domain.Entities.Mission;

namespace Mission.Infrastructure.Persistence;

public sealed class MissionDbContext(
    DbContextOptions<MissionDbContext> options)
    : DbContext(options)
{
    public DbSet<MissionEntity> Missions => Set<MissionEntity>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(MissionDbContext).Assembly);

        modelBuilder.Entity<OutboxMessage>(builder =>
        {
            builder.ToTable("outbox_messages");
            builder.HasKey(message => message.Id);
            builder.Property(message => message.Type).HasMaxLength(200).IsRequired();
            builder.Property(message => message.Payload).IsRequired();
            builder.HasIndex(message => new { message.ProcessedAt, message.OccurredAt });
        });

        base.OnModelCreating(modelBuilder);
    }
}
