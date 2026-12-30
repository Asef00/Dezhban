using Microsoft.EntityFrameworkCore;

namespace Personnel.Api;

public sealed class PersonnelDb(DbContextOptions<PersonnelDb> options) : DbContext(options)
{
    public DbSet<Person> Personnel => Set<Person>();
    public DbSet<MissionAssignment> Assignments => Set<MissionAssignment>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>().ToTable("personnel").HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Person>().Property(x => x.Name).HasMaxLength(200).IsRequired();
        modelBuilder.Entity<Person>().Property(x => x.Email).HasMaxLength(320).IsRequired();
        modelBuilder.Entity<MissionAssignment>().ToTable("mission_assignments").HasIndex(x => new { x.PersonnelId, x.MissionId }).IsUnique();
        modelBuilder.Entity<MissionAssignment>().HasOne<Person>().WithMany(x => x.Assignments).HasForeignKey(x => x.PersonnelId).OnDelete(DeleteBehavior.Cascade);
    }
}
public sealed class Person { public Guid Id { get; set; } public string Name { get; set; } = ""; public string Email { get; set; } = ""; public List<MissionAssignment> Assignments { get; set; } = []; }
public sealed class MissionAssignment { public Guid Id { get; set; } public Guid PersonnelId { get; set; } public Guid MissionId { get; set; } public DateTimeOffset AssignedAt { get; set; } }
