using Microsoft.EntityFrameworkCore;

namespace Notification.Api;

public sealed class NotificationDb(DbContextOptions<NotificationDb> options) : DbContext(options)
{
    public DbSet<NotificationRecord> Notifications => Set<NotificationRecord>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<NotificationRecord>().ToTable("notifications").HasIndex(x => x.EventId).IsUnique();
        modelBuilder.Entity<NotificationRecord>().Property(x => x.EventType).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<NotificationRecord>().Property(x => x.Message).HasMaxLength(1000).IsRequired();
    }
}
public sealed class NotificationRecord { public Guid Id { get; set; } public Guid EventId { get; set; } public Guid MissionId { get; set; } public string EventType { get; set; } = ""; public string Message { get; set; } = ""; public DateTimeOffset OccurredAt { get; set; } public DateTimeOffset ReceivedAt { get; set; } }
