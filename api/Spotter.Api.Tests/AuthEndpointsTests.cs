using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc.Testing;
using Spotter.Api.Domain;
using Spotter.Api.Features.Auth;

namespace Spotter.Api.Tests;

public class AuthEndpointsTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private const string Password = "s3cure-pass";

    // Tests share one database, so every test registers its own user.
    private static string NewEmail() => $"user-{Guid.NewGuid():N}@example.com";

    private async Task<AuthResponse> RegisterAsync(HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync(
            "/auth/register",
            new RegisterRequest(email, Password, "Juan Tester", Level.Intermediate, [2, 3]),
            Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<AuthResponse>(Json))!;
    }

    [Fact]
    public async Task Register_Returns_Token_And_Profile()
    {
        var client = factory.CreateClient();
        var email = NewEmail();

        var auth = await RegisterAsync(client, email.ToUpperInvariant());

        Assert.False(string.IsNullOrWhiteSpace(auth.Token));
        Assert.Equal(email, auth.User.Email); // stored lower-case
        Assert.Equal(Level.Intermediate, auth.User.Level);
        Assert.Equal(["Calisthenics", "Running"], auth.User.Disciplines.Select(d => d.Name));
    }

    [Fact]
    public async Task Register_With_Existing_Email_Returns_Conflict()
    {
        var client = factory.CreateClient();
        var email = NewEmail();
        await RegisterAsync(client, email);

        var response = await client.PostAsJsonAsync(
            "/auth/register",
            new RegisterRequest(email, Password, "Someone Else", Level.Beginner, null),
            Json);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData("not-an-email", Password, "Juan")]
    [InlineData("ok@example.com", "short", "Juan")]
    [InlineData("ok@example.com", Password, "J")]
    public async Task Register_With_Invalid_Data_Returns_BadRequest(string email, string password, string name)
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/auth/register",
            new RegisterRequest(email, password, name, Level.Beginner, null),
            Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_With_Valid_Credentials_Returns_Token()
    {
        var client = factory.CreateClient();
        var email = NewEmail();
        await RegisterAsync(client, email);

        var response = await client.PostAsJsonAsync("/auth/login", new LoginRequest(email, Password), Json);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>(Json);
        Assert.Equal(email, auth!.User.Email);
    }

    [Fact]
    public async Task Login_With_Wrong_Password_Returns_Unauthorized()
    {
        var client = factory.CreateClient();
        var email = NewEmail();
        await RegisterAsync(client, email);

        var response = await client.PostAsJsonAsync("/auth/login", new LoginRequest(email, "wrong-password"), Json);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_Without_Token_Returns_Unauthorized()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_With_Token_Returns_And_Updates_Profile()
    {
        var client = factory.CreateClient();
        var auth = await RegisterAsync(client, NewEmail());
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth.Token);

        var me = await client.GetFromJsonAsync<UserDto>("/me", Json);
        Assert.Equal(auth.User.Id, me!.Id);

        var update = await client.PutAsJsonAsync(
            "/me",
            new UpdateProfileRequest("New Name", Level.Advanced, [6]),
            Json);
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var updated = await client.GetFromJsonAsync<UserDto>("/me", Json);
        Assert.Equal("New Name", updated!.DisplayName);
        Assert.Equal(Level.Advanced, updated.Level);
        Assert.Equal(["Yoga"], updated.Disciplines.Select(d => d.Name));
    }

    [Fact]
    public async Task Disciplines_Are_Public()
    {
        var client = factory.CreateClient();

        var disciplines = await client.GetFromJsonAsync<List<DisciplineDto>>("/disciplines", Json);

        Assert.Equal(6, disciplines!.Count);
    }
}
