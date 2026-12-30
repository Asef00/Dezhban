using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MissionEntity = Mission.Domain.Entities.Mission;

namespace Mission.Infrastructure.Persistence.Configurations;

public sealed class MissionConfiguration
    : IEntityTypeConfiguration<MissionEntity>
{
    public void Configure(EntityTypeBuilder<MissionEntity> builder)
    {
        builder.ToTable("missions");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.Description)
            .HasMaxLength(2000);

        builder.Property(m => m.Destination)
            .HasMaxLength(300)
            .IsRequired();

        builder.Property(m => m.Status)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(m => m.StartDate).IsRequired();
        builder.Property(m => m.EndDate).IsRequired();
        builder.Property(m => m.CreatedAt).IsRequired();
        builder.Property(m => m.UpdatedAt).IsRequired();

        builder.HasIndex(m => m.Status);
        builder.HasIndex(m => m.CreatedAt);
    }
}