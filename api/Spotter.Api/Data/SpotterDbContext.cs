using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Spotter.Api.Domain;

namespace Spotter.Api.Data;

public class SpotterDbContext(DbContextOptions<SpotterDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Discipline> Disciplines => Set<Discipline>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<TrainingSession> Sessions => Set<TrainingSession>();
    public DbSet<SessionParticipant> SessionParticipants => Set<SessionParticipant>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.HasPostgresExtension("postgis");

        b.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Email).HasMaxLength(254);
            e.Property(u => u.DisplayName).HasMaxLength(80);
            e.Property(u => u.Level).HasConversion<string>().HasMaxLength(20);
            e.HasMany(u => u.Disciplines)
                .WithMany()
                .UsingEntity(j => j.ToTable("user_disciplines"));
        });

        b.Entity<Discipline>(e =>
        {
            e.ToTable("disciplines");
            e.HasIndex(d => d.Name).IsUnique();
            e.Property(d => d.Name).HasMaxLength(50);
            e.HasData(SeedData.Disciplines);
        });

        b.Entity<Place>(e =>
        {
            e.ToTable("places");
            e.Property(p => p.Name).HasMaxLength(120);
            e.Property(p => p.Address).HasMaxLength(250);
            e.Property(p => p.Kind).HasConversion<string>().HasMaxLength(20);
            e.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(p => p.Location).HasColumnType("geography (point, 4326)");
            e.HasIndex(p => p.Location).HasMethod("gist");
            e.HasIndex(p => p.GooglePlaceId).IsUnique();
            e.HasOne(p => p.CreatedBy).WithMany().OnDelete(DeleteBehavior.SetNull);
            e.HasData(SeedData.Places);
        });

        b.Entity<TrainingSession>(e =>
        {
            e.ToTable("sessions");
            e.Property(s => s.Level).HasConversion<string>().HasMaxLength(20);
            e.Property(s => s.Description).HasMaxLength(500);
            e.HasIndex(s => s.StartsAt);
            e.HasOne(s => s.Place).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Organizer).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Discipline).WithMany().OnDelete(DeleteBehavior.Restrict);
            e.ToTable(t =>
            {
                t.HasCheckConstraint("ck_sessions_capacity", "\"Capacity\" BETWEEN 2 AND 50");
                t.HasCheckConstraint("ck_sessions_duration", "\"DurationMin\" BETWEEN 15 AND 480");
            });
        });

        b.Entity<SessionParticipant>(e =>
        {
            e.ToTable("session_participants");
            e.HasKey(p => new { p.SessionId, p.UserId });
            e.HasOne(p => p.Session).WithMany(s => s.Participants).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(p => p.User).WithMany().OnDelete(DeleteBehavior.Cascade);
        });
    }
}
