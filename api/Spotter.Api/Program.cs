using Microsoft.EntityFrameworkCore;
using Spotter.Api.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:Default.");

builder.Services.AddDbContext<SpotterDbContext>(options =>
    options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite()));

builder.Services.AddOpenApi();
builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    // In Development, apply pending migrations on startup.
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<SpotterDbContext>().Database.Migrate();
}

app.MapGet("/", () => Results.Ok(new { name = "Spotter API", status = "ok" }));
app.MapHealthChecks("/health");

app.Run();

// Lets the test project spin up the API with WebApplicationFactory
public partial class Program { }
