using Microsoft.EntityFrameworkCore;
using Spotter.Api.Data;
using Spotter.Api.Domain;
using Spotter.Api.Features.Auth;

namespace Spotter.Api.Features.Sessions;

public record CreateSessionRequest(
    Guid PlaceId,
    int DisciplineId,
    DateTimeOffset StartsAt,
    int DurationMin,
    Level? Level,
    int Capacity,
    string? Description);

public record PersonDto(Guid Id, string DisplayName, Level Level);

public record SessionSummaryDto(
    Guid Id,
    Guid PlaceId,
    string PlaceName,
    string Discipline,
    DateTimeOffset StartsAt,
    int DurationMin,
    Level? Level,
    int Capacity,
    int ParticipantCount,
    bool IsJoined,
    bool IsOrganizer);

public record SessionDetailDto(
    Guid Id,
    Guid PlaceId,
    string PlaceName,
    string PlaceAddress,
    string Discipline,
    DateTimeOffset StartsAt,
    int DurationMin,
    Level? Level,
    int Capacity,
    string? Description,
    PersonDto Organizer,
    PersonDto[] Participants,
    bool IsJoined,
    bool IsOrganizer,
    bool IsCancelled);

public static class SessionEndpoints
{
    public const int MinCapacity = 2;
    public const int MaxCapacity = 50;

    public static IEndpointRouteBuilder MapSessionEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/sessions").WithTags("Sessions").RequireAuthorization();
        group.MapPost("/", Create).WithName("CreateSession");
        group.MapGet("/{id:guid}", GetById).WithName("GetSession");
        group.MapPost("/{id:guid}/join", Join).WithName("JoinSession");
        group.MapDelete("/{id:guid}/join", Leave).WithName("LeaveSession");
        group.MapDelete("/{id:guid}", Cancel).WithName("CancelSession");

        app.MapGet("/me/sessions", GetMine).WithTags("Sessions").RequireAuthorization().WithName("GetMySessions");
        app.MapGet("/places/{placeId:guid}/sessions", GetForPlace).WithTags("Sessions").RequireAuthorization().WithName("GetPlaceSessions");

        return app;
    }

    private static async Task<IResult> Create(
        CreateSessionRequest request,
        HttpContext http,
        SpotterDbContext db,
        TimeProvider clock,
        CancellationToken ct)
    {
        var now = clock.GetUtcNow();
        var errors = new Dictionary<string, string[]>();
        if (request.StartsAt < now.AddMinutes(5)) errors["startsAt"] = ["Pick a time in the future."];
        if (request.StartsAt > now.AddDays(60)) errors["startsAt"] = ["Sessions can be planned up to 60 days ahead."];
        if (request.DurationMin is < 15 or > 480) errors["durationMin"] = ["Duration must be between 15 minutes and 8 hours."];
        if (request.Capacity is < MinCapacity or > MaxCapacity) errors["capacity"] = [$"Capacity must be between {MinCapacity} and {MaxCapacity}."];
        if (request.Level is { } level && !Enum.IsDefined(level)) errors["level"] = ["Unknown level."];
        if (request.Description?.Length > 500) errors["description"] = ["Keep the description under 500 characters."];
        if (!await db.Places.AnyAsync(p => p.Id == request.PlaceId && p.Status == PlaceStatus.Approved, ct))
            errors["placeId"] = ["Unknown place."];
        if (!await db.Disciplines.AnyAsync(d => d.Id == request.DisciplineId, ct))
            errors["disciplineId"] = ["Unknown discipline."];
        if (errors.Count > 0) return Results.ValidationProblem(errors);

        var userId = http.User.GetUserId();
        var session = new TrainingSession
        {
            Id = Guid.NewGuid(),
            PlaceId = request.PlaceId,
            OrganizerId = userId,
            DisciplineId = request.DisciplineId,
            StartsAt = request.StartsAt.ToUniversalTime(),
            DurationMin = request.DurationMin,
            Level = request.Level,
            Capacity = request.Capacity,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            CreatedAt = now,
        };
        // The organizer takes the first spot.
        session.Participants.Add(new SessionParticipant { SessionId = session.Id, UserId = userId, JoinedAt = now });

        db.Sessions.Add(session);
        await db.SaveChangesAsync(ct);

        var detail = await LoadDetail(db, session.Id, userId, ct);
        return Results.Created($"/sessions/{session.Id}", detail);
    }

    private static async Task<IResult> GetById(Guid id, HttpContext http, SpotterDbContext db, CancellationToken ct)
    {
        var detail = await LoadDetail(db, id, http.User.GetUserId(), ct);
        return detail is null ? Results.NotFound() : Results.Ok(detail);
    }

    private static async Task<IResult> Join(
        Guid id,
        HttpContext http,
        SpotterDbContext db,
        TimeProvider clock,
        CancellationToken ct)
    {
        var userId = http.User.GetUserId();
        var now = clock.GetUtcNow();

        await using var tx = await db.Database.BeginTransactionAsync(ct);

        // Lock the session row so two people can't take the last spot at the same time.
        var session = await db.Sessions
            .FromSql($"SELECT * FROM sessions WHERE \"Id\" = {id} FOR UPDATE")
            .FirstOrDefaultAsync(ct);

        if (session is null) return Results.NotFound();
        if (session.CancelledAt is not null) return Conflict("This session was cancelled.");
        if (session.StartsAt <= now) return Conflict("This session already started.");

        var participants = db.SessionParticipants.Where(p => p.SessionId == id);
        if (await participants.AnyAsync(p => p.UserId == userId, ct))
            return Results.Ok(await LoadDetail(db, id, userId, ct)); // already in: joining is idempotent
        if (await participants.CountAsync(ct) >= session.Capacity) return Conflict("This session is full.");

        db.SessionParticipants.Add(new SessionParticipant { SessionId = id, UserId = userId, JoinedAt = now });
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        return Results.Ok(await LoadDetail(db, id, userId, ct));
    }

    private static async Task<IResult> Leave(Guid id, HttpContext http, SpotterDbContext db, CancellationToken ct)
    {
        var userId = http.User.GetUserId();
        var session = await db.Sessions.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, ct);
        if (session is null) return Results.NotFound();
        if (session.OrganizerId == userId) return Conflict("Organizers can't leave their own session. Cancel it instead.");

        await db.SessionParticipants.Where(p => p.SessionId == id && p.UserId == userId).ExecuteDeleteAsync(ct);
        return Results.Ok(await LoadDetail(db, id, userId, ct));
    }

    private static async Task<IResult> Cancel(
        Guid id,
        HttpContext http,
        SpotterDbContext db,
        TimeProvider clock,
        CancellationToken ct)
    {
        var userId = http.User.GetUserId();
        var session = await db.Sessions.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (session is null) return Results.NotFound();
        if (session.OrganizerId != userId) return Results.Forbid();

        session.CancelledAt ??= clock.GetUtcNow();
        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }

    private static async Task<IResult> GetMine(HttpContext http, SpotterDbContext db, TimeProvider clock, CancellationToken ct)
    {
        var userId = http.User.GetUserId();
        var now = clock.GetUtcNow();
        var sessions = await Summaries(
                db.Sessions.Where(s => s.Participants.Any(p => p.UserId == userId)),
                userId,
                now)
            .ToListAsync(ct);
        return Results.Ok(sessions);
    }

    private static async Task<IResult> GetForPlace(
        Guid placeId,
        HttpContext http,
        SpotterDbContext db,
        TimeProvider clock,
        CancellationToken ct)
    {
        var userId = http.User.GetUserId();
        var now = clock.GetUtcNow();
        var sessions = await Summaries(db.Sessions.Where(s => s.PlaceId == placeId), userId, now)
            .Take(30)
            .ToListAsync(ct);
        return Results.Ok(sessions);
    }

    /// <summary>Upcoming, not cancelled sessions from <paramref name="query"/>, soonest first.</summary>
    private static IQueryable<SessionSummaryDto> Summaries(IQueryable<TrainingSession> query, Guid userId, DateTimeOffset now) =>
        query
            .AsNoTracking()
            .Where(s => s.CancelledAt == null && s.StartsAt > now.AddHours(-1))
            .OrderBy(s => s.StartsAt)
            .Select(s => new SessionSummaryDto(
                s.Id,
                s.PlaceId,
                s.Place.Name,
                s.Discipline.Name,
                s.StartsAt,
                s.DurationMin,
                s.Level,
                s.Capacity,
                s.Participants.Count,
                s.Participants.Any(p => p.UserId == userId),
                s.OrganizerId == userId));

    private static async Task<SessionDetailDto?> LoadDetail(SpotterDbContext db, Guid id, Guid userId, CancellationToken ct)
    {
        var s = await db.Sessions
            .AsNoTracking()
            .Include(x => x.Place)
            .Include(x => x.Discipline)
            .Include(x => x.Organizer)
            .Include(x => x.Participants.OrderBy(p => p.JoinedAt)).ThenInclude(p => p.User)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        if (s is null) return null;

        return new SessionDetailDto(
            s.Id,
            s.PlaceId,
            s.Place.Name,
            s.Place.Address,
            s.Discipline.Name,
            s.StartsAt,
            s.DurationMin,
            s.Level,
            s.Capacity,
            s.Description,
            ToPerson(s.Organizer),
            s.Participants.Select(p => ToPerson(p.User)).ToArray(),
            s.Participants.Any(p => p.UserId == userId),
            s.OrganizerId == userId,
            s.CancelledAt is not null);
    }

    public static PersonDto ToPerson(User u) => new(u.Id, u.DisplayName, u.Level);

    private static IResult Conflict(string title) =>
        Results.Problem(statusCode: StatusCodes.Status409Conflict, title: title);
}
