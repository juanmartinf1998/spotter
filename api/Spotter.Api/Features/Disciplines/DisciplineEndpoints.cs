using Microsoft.EntityFrameworkCore;
using Spotter.Api.Data;
using Spotter.Api.Features.Auth;

namespace Spotter.Api.Features.Disciplines;

public static class DisciplineEndpoints
{
    public static IEndpointRouteBuilder MapDisciplineEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/disciplines", async (SpotterDbContext db, CancellationToken ct) =>
                await db.Disciplines
                    .AsNoTracking()
                    .OrderBy(d => d.Id)
                    .Select(d => new DisciplineDto(d.Id, d.Name))
                    .ToListAsync(ct))
            .WithTags("Disciplines")
            .WithName("GetDisciplines");

        return app;
    }
}
