using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using Spotter.Api.Data;
using Spotter.Api.Domain;

namespace Spotter.Api.Features.Places;

public record PlaceDto(
    Guid Id,
    string Name,
    string Kind,
    string Address,
    double Latitude,
    double Longitude,
    double? DistanceMeters);

public static class PlaceEndpoints
{
    public const double DefaultRadiusKm = 10;
    public const double MaxRadiusKm = 50;
    public const int MaxResults = 50;

    public static RouteGroupBuilder MapPlaceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/places").WithTags("Places");

        group.MapGet("/", GetNearby).WithName("GetNearbyPlaces");
        group.MapGet("/{id:guid}", GetById).WithName("GetPlace");

        return group;
    }

    /// <summary>Approved places within <paramref name="radiusKm"/> of a point, closest first.</summary>
    private static async Task<IResult> GetNearby(
        double? lat,
        double? lng,
        double? radiusKm,
        SpotterDbContext db,
        CancellationToken ct)
    {
        if (lat is null || lng is null)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["lat,lng"] = ["Both lat and lng are required."],
            });
        }

        if (lat is < -90 or > 90 || lng is < -180 or > 180)
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                ["lat,lng"] = ["lat must be between -90 and 90 and lng between -180 and 180."],
            });
        }

        var radius = Math.Clamp(radiusKm ?? DefaultRadiusKm, 0.1, MaxRadiusKm);
        var radiusMeters = radius * 1000;
        var origin = new Point(lng.Value, lat.Value) { SRID = 4326 };

        // Location is a geography column, so Distance/IsWithinDistance are in meters
        // and IsWithinDistance can use the GiST index (ST_DWithin).
        var places = await db.Places
            .AsNoTracking()
            .Where(p => p.Status == PlaceStatus.Approved && p.Location.IsWithinDistance(origin, radiusMeters))
            .Select(p => new { Place = p, Distance = p.Location.Distance(origin) })
            .OrderBy(x => x.Distance)
            .Take(MaxResults)
            .ToListAsync(ct);

        return Results.Ok(places.Select(x => ToDto(x.Place, x.Distance)));
    }

    private static async Task<IResult> GetById(Guid id, SpotterDbContext db, CancellationToken ct)
    {
        var place = await db.Places
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.Status == PlaceStatus.Approved, ct);

        return place is null ? Results.NotFound() : Results.Ok(ToDto(place, null));
    }

    private static PlaceDto ToDto(Place p, double? distance) => new(
        p.Id,
        p.Name,
        p.Kind.ToString(),
        p.Address,
        p.Location.Y,
        p.Location.X,
        distance is null ? null : Math.Round(distance.Value));
}
