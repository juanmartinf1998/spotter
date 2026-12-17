using System.Net.Mail;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Spotter.Api.Data;
using Spotter.Api.Domain;

namespace Spotter.Api.Features.Auth;

public record RegisterRequest(
    string Email,
    string Password,
    string DisplayName,
    Level Level,
    int[]? DisciplineIds);

public record LoginRequest(string Email, string Password);

public record UpdateProfileRequest(string DisplayName, Level Level, int[]? DisciplineIds);

public record DisciplineDto(int Id, string Name);

public record UserDto(Guid Id, string Email, string DisplayName, Level Level, DisciplineDto[] Disciplines);

public record AuthResponse(string Token, DateTimeOffset ExpiresAt, UserDto User);

public static class AuthEndpoints
{
    public const int MinPasswordLength = 8;

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("/auth").WithTags("Auth");
        auth.MapPost("/register", Register).WithName("Register");
        auth.MapPost("/login", Login).WithName("Login");

        var me = app.MapGroup("/me").WithTags("Profile").RequireAuthorization();
        me.MapGet("/", GetMe).WithName("GetMe");
        me.MapPut("/", UpdateMe).WithName("UpdateMe");

        return app;
    }

    private static async Task<IResult> Register(
        RegisterRequest request,
        SpotterDbContext db,
        IPasswordHasher<User> hasher,
        TokenService tokens,
        TimeProvider clock,
        CancellationToken ct)
    {
        var errors = new Dictionary<string, string[]>();
        var email = NormalizeEmail(request.Email);
        if (email is null) errors["email"] = ["Enter a valid email address."];
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < MinPasswordLength)
            errors["password"] = [$"Password must be at least {MinPasswordLength} characters."];
        AddProfileErrors(errors, request.DisplayName, request.Level);
        if (errors.Count > 0) return Results.ValidationProblem(errors);

        if (await db.Users.AnyAsync(u => u.Email == email, ct))
        {
            return Results.Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "An account with this email already exists.");
        }

        var disciplines = await LoadDisciplines(db, request.DisciplineIds, ct);
        if (disciplines is null)
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["disciplineIds"] = ["Unknown discipline."] });

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email!,
            DisplayName = request.DisplayName.Trim(),
            PasswordHash = "",
            Level = request.Level,
            CreatedAt = clock.GetUtcNow(),
            Disciplines = disciplines,
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync(ct);

        var token = tokens.CreateToken(user);
        return Results.Created("/me", new AuthResponse(token.Token, token.ExpiresAt, ToDto(user)));
    }

    private static async Task<IResult> Login(
        LoginRequest request,
        SpotterDbContext db,
        IPasswordHasher<User> hasher,
        TokenService tokens,
        CancellationToken ct)
    {
        var email = NormalizeEmail(request.Email);
        var user = email is null
            ? null
            : await db.Users.Include(u => u.Disciplines).FirstOrDefaultAsync(u => u.Email == email, ct);

        var result = user is null
            ? PasswordVerificationResult.Failed
            : hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password ?? "");

        if (user is null || result == PasswordVerificationResult.Failed)
        {
            // Same answer for unknown email and wrong password, so emails can't be probed.
            return Results.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Wrong email or password.");
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, request.Password!);
            await db.SaveChangesAsync(ct);
        }

        var token = tokens.CreateToken(user);
        return Results.Ok(new AuthResponse(token.Token, token.ExpiresAt, ToDto(user)));
    }

    private static async Task<IResult> GetMe(HttpContext http, SpotterDbContext db, CancellationToken ct)
    {
        var userId = http.User.GetUserId();
        var user = await db.Users.AsNoTracking().Include(u => u.Disciplines).FirstOrDefaultAsync(u => u.Id == userId, ct);
        return user is null ? Results.Unauthorized() : Results.Ok(ToDto(user));
    }

    private static async Task<IResult> UpdateMe(
        UpdateProfileRequest request,
        HttpContext http,
        SpotterDbContext db,
        CancellationToken ct)
    {
        var errors = new Dictionary<string, string[]>();
        AddProfileErrors(errors, request.DisplayName, request.Level);
        if (errors.Count > 0) return Results.ValidationProblem(errors);

        var userId = http.User.GetUserId();
        var user = await db.Users.Include(u => u.Disciplines).FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null) return Results.Unauthorized();

        var disciplines = await LoadDisciplines(db, request.DisciplineIds, ct);
        if (disciplines is null)
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["disciplineIds"] = ["Unknown discipline."] });

        user.DisplayName = request.DisplayName.Trim();
        user.Level = request.Level;
        user.Disciplines.Clear();
        user.Disciplines.AddRange(disciplines);
        await db.SaveChangesAsync(ct);

        return Results.Ok(ToDto(user));
    }

    private static void AddProfileErrors(Dictionary<string, string[]> errors, string? displayName, Level level)
    {
        var name = displayName?.Trim() ?? "";
        if (name.Length is < 2 or > 80) errors["displayName"] = ["Name must be between 2 and 80 characters."];
        if (!Enum.IsDefined(level)) errors["level"] = ["Unknown level."];
    }

    /// <summary>Returns the requested disciplines, or null if any id doesn't exist.</summary>
    private static async Task<List<Discipline>?> LoadDisciplines(SpotterDbContext db, int[]? ids, CancellationToken ct)
    {
        var distinct = (ids ?? []).Distinct().ToArray();
        if (distinct.Length == 0) return [];

        var found = await db.Disciplines.Where(d => distinct.Contains(d.Id)).ToListAsync(ct);
        return found.Count == distinct.Length ? found : null;
    }

    private static string? NormalizeEmail(string? email)
    {
        var trimmed = email?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(trimmed) || trimmed.Length > 254) return null;
        return MailAddress.TryCreate(trimmed, out var parsed) && parsed.Address == trimmed ? trimmed : null;
    }

    public static UserDto ToDto(User user) => new(
        user.Id,
        user.Email,
        user.DisplayName,
        user.Level,
        user.Disciplines.OrderBy(d => d.Id).Select(d => new DisciplineDto(d.Id, d.Name)).ToArray());
}
