using NetTopologySuite.Geometries;

namespace Spotter.Api.Domain;

public enum Level
{
    Beginner,
    Intermediate,
    Advanced,
}

public enum PlaceKind
{
    Gym,
    PublicSpace,
}

public enum PlaceStatus
{
    Pending,
    Approved,
}

public class User
{
    public Guid Id { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public required string DisplayName { get; set; }
    public Level Level { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public List<Discipline> Disciplines { get; set; } = [];
}

public class Discipline
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

public class Place
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public PlaceKind Kind { get; set; }
    public required string Address { get; set; }

    /// <summary>WGS84 point (SRID 4326). X = longitude, Y = latitude.</summary>
    public required Point Location { get; set; }

    /// <summary>Google Places ID, when the place was imported or picked from Google.</summary>
    public string? GooglePlaceId { get; set; }

    public PlaceStatus Status { get; set; }
    public Guid? CreatedById { get; set; }
    public User? CreatedBy { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class TrainingSession
{
    public Guid Id { get; set; }
    public Guid PlaceId { get; set; }
    public Place Place { get; set; } = null!;
    public Guid OrganizerId { get; set; }
    public User Organizer { get; set; } = null!;
    public int DisciplineId { get; set; }
    public Discipline Discipline { get; set; } = null!;
    public DateTimeOffset StartsAt { get; set; }
    public int DurationMin { get; set; }

    /// <summary>Required level. Null means open to all levels.</summary>
    public Level? Level { get; set; }

    public int Capacity { get; set; }
    public string? Description { get; set; }
    public DateTimeOffset? CancelledAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }

    public List<SessionParticipant> Participants { get; set; } = [];
}

public class SessionParticipant
{
    public Guid SessionId { get; set; }
    public TrainingSession Session { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public DateTimeOffset JoinedAt { get; set; }
}
