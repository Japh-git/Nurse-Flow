using Microsoft.EntityFrameworkCore;
using NurseQ.Domain.Entities;
using NurseQ.Domain.Enums;

namespace NurseQ.Infrastructure.Data;

public class NurseQDbContext : DbContext
{
    public NurseQDbContext(DbContextOptions<NurseQDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Nurse> Nurses => Set<Nurse>();
    public DbSet<QueueCounter> QueueCounters => Set<QueueCounter>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.TicketNumber).HasMaxLength(20).IsRequired();
            entity.HasIndex(t => t.TicketNumber).IsUnique();
            entity.Property(t => t.PatientName).HasMaxLength(200).IsRequired();
            entity.Property(t => t.Reason).HasMaxLength(500);
            entity.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(t => t.Priority).HasConversion<string>().HasMaxLength(20);

            entity.HasOne(t => t.AssignedNurse)
                  .WithMany(n => n.AssignedTickets)
                  .HasForeignKey(t => t.AssignedNurseId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Nurse>(entity =>
        {
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Username).HasMaxLength(100).IsRequired();
            entity.HasIndex(n => n.Username).IsUnique();
            entity.Property(n => n.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(n => n.LastName).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<QueueCounter>(entity =>
        {
            entity.HasKey(q => q.Id);
            entity.HasIndex(q => q.Date).IsUnique();
        });

        // Seed a default nurse account
        modelBuilder.Entity<Nurse>().HasData(new Nurse
        {
            Id = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890"),
            FirstName = "Admin",
            LastName = "Infirmier",
            Username = "admin",
            // Password: "admin123" hashed with BCrypt
            PasswordHash = "$2a$11$K3rCKv1pOIqJH8bKW0K0SOvUjX9Zz0qKlP8PqKnYqO6kXqZJqN0Gu",
            IsActive = true,
            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
