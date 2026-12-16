using Microsoft.EntityFrameworkCore;
using Spotter.Api.Data;
using Spotter.Api.Features.Places;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:Default.");

builder.Services.AddDbContext<SpotterDbContext>(options =>
    options.UseNpgsql(connectionString, npgsql => npgsql.UseNetTopologySuite()));

builder.Services.AddOpenApi();

// Lets Expo web (http://localhost:8081) call the API during development.
const string DevCorsPolicy = "DevCors";
builder.Services.AddCors(options => options.AddPolicy(DevCorsPolicy, policy =>
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddHealthChecks()
    .AddNpgSql(connectionString);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseCors(DevCorsPolicy);

    // In Development, apply pending migrations on startup.
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<SpotterDbContext>().Database.Migrate();
}

app.MapGet("/", () => Results.Ok(new { name = "Spotter API", status = "ok" }));
app.MapHealthChecks("/health");
app.MapPlaceEndpoints();

app.Run();

// Lets the test project spin up the API with WebApplicationFactory
public partial class Program { }
