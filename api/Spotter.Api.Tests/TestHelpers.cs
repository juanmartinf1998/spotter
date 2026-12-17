using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using Spotter.Api.Domain;
using Spotter.Api.Features.Auth;

namespace Spotter.Api.Tests;

public static class TestHelpers
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    /// <summary>Registers a fresh user and returns a client that sends their token.</summary>
    public static async Task<(HttpClient Client, UserDto User)> CreateUserClientAsync(
        this WebApplicationFactory<Program> factory,
        Level level = Level.Intermediate,
        int[]? disciplineIds = null,
        string? name = null)
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/auth/register",
            new RegisterRequest(
                $"user-{Guid.NewGuid():N}@example.com",
                "s3cure-pass",
                name ?? "Test User",
                level,
                disciplineIds ?? [2]),
            Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var auth = (await response.Content.ReadFromJsonAsync<AuthResponse>(Json))!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);
        return (client, auth.User);
    }
}
