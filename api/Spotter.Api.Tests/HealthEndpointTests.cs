using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Spotter.Api.Tests;

// Requires Postgres running (docker compose up -d locally, or the CI service).
public class HealthEndpointTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Get_Health_Returns_Ok_When_Database_Is_Up()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
