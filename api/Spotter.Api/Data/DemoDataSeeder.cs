using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Spotter.Api.Domain;

namespace Spotter.Api.Data;

/// <summary>
/// Fills a development database with demo people and sessions so the app has something to show.
/// Runs only when "SeedDemoData" is true (appsettings.Development.json) and only once.
/// Every demo account uses the password <see cref="DemoPassword"/>.
/// </summary>
public static class DemoDataSeeder
{
    public const string DemoPassword = "demo-pass";
    private const string DemoDomain = "@demo.spotter.app";

    private static readonly (string Name, Level Level, int[] Disciplines)[] People =
    [
        ("Sofía Gómez", Level.Intermediate, [2, 4]),
        ("Mateo Fernández", Level.Beginner, [1, 3]),
        ("Valentina Ruiz", Level.Advanced, [2, 5]),
        ("Lucas Martínez", Level.Intermediate, [1, 2]),
        ("Camila López", Level.Beginner, [3, 6]),
        ("Tomás Díaz", Level.Advanced, [1, 5]),
        ("Martina Sosa", Level.Intermediate, [3, 4]),
        ("Joaquín Romero", Level.Beginner, [2, 3]),
    ];

    // Place ids from SeedData: Mendoza (0002-...) and Buenos Aires (0001-...).
    private static readonly (string PlaceId, int Discipline, int DayOffset, int Hour, Level? Level, int Capacity, int Organizer, int[] Joiners)[] Sessions =
    [
        ("0b6c5f6e-0002-4000-8000-000000000001", 3, 1, 8, null, 10, 4, [1, 6, 7]),
        ("0b6c5f6e-0002-4000-8000-000000000001", 2, 2, 19, Level.Intermediate, 6, 0, [3, 7]),
        ("0b6c5f6e-0002-4000-8000-000000000002", 4, 1, 18, null, 8, 6, [0, 4]),
        ("0b6c5f6e-0002-4000-8000-000000000003", 3, 3, 7, Level.Advanced, 5, 2, [5]),
        ("0b6c5f6e-0002-4000-8000-000000000004", 2, 1, 20, Level.Beginner, 6, 7, [1]),
        ("0b6c5f6e-0002-4000-8000-000000000004", 1, 4, 10, null, 4, 3, [5, 1]),
        ("0b6c5f6e-0002-4000-8000-000000000009", 6, 2, 9, null, 12, 4, [6, 0]),
        ("0b6c5f6e-0002-4000-8000-000000000001", 2, -5, 19, null, 6, 0, [2, 3, 7]),
        ("0b6c5f6e-0002-4000-8000-000000000004", 5, -3, 18, Level.Advanced, 6, 5, [2]),
        ("0b6c5f6e-0001-4000-8000-000000000001", 3, 1, 7, null, 15, 6, [1, 4]),
        ("0b6c5f6e-0001-4000-8000-000000000002", 2, 2, 18, Level.Intermediate, 6, 3, [0]),
        ("0b6c5f6e-0001-4000-8000-000000000004", 4, 3, 19, null, 8, 0, [6, 7]),
    ];

    public static async Task SeedAsync(SpotterDbContext db, IPasswordHasher<User> hasher, TimeProvider clock, CancellationToken ct = default)
    {
        if (await db.Users.AnyAsync(u => u.Email.EndsWith(DemoDomain), ct)) return;

        var now = clock.GetUtcNow();
        var disciplines = await db.Disciplines.ToDictionaryAsync(d => d.Id, ct);

        var users = People.Select((p, i) =>
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = $"demo{i + 1}{DemoDomain}",
                DisplayName = p.Name,
                PasswordHash = "",
                Level = p.Level,
                CreatedAt = now,
                Disciplines = p.Disciplines.Select(id => disciplines[id]).ToList(),
            };
            user.PasswordHash = hasher.HashPassword(user, DemoPassword);
            return user;
        }).ToList();
        db.Users.AddRange(users);

        // Argentina is UTC-3 all year, so "19 hs" local is 22:00 UTC.
        var todayLocal = now.ToOffset(TimeSpan.FromHours(-3)).Date;
        foreach (var s in Sessions)
        {
            var startsAt = new DateTimeOffset(todayLocal.AddDays(s.DayOffset).AddHours(s.Hour), TimeSpan.FromHours(-3));
            var session = new TrainingSession
            {
                Id = Guid.NewGuid(),
                PlaceId = Guid.Parse(s.PlaceId),
                OrganizerId = users[s.Organizer].Id,
                DisciplineId = s.Discipline,
                StartsAt = startsAt.ToUniversalTime(),
                DurationMin = 60,
                Level = s.Level,
                Capacity = s.Capacity,
                Description = "Demo session. Come say hi!",
                CreatedAt = now,
            };
            foreach (var who in new[] { s.Organizer }.Concat(s.Joiners))
            {
                session.Participants.Add(new SessionParticipant { SessionId = session.Id, UserId = users[who].Id, JoinedAt = now });
            }
            db.Sessions.Add(session);
        }

        await db.SaveChangesAsync(ct);
    }
}
