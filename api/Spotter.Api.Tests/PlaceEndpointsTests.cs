using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Spotter.Api.Features.Places;

namespace Spotter.Api.Tests;

// Uses the seeded Buenos Aires and Mendoza places from the migrations.
public class PlaceEndpointsTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    // Parque Centenario
    private const double Lat = -34.6066;
    private const double Lng = -58.4357;

    [Fact]
    public async Task Get_Nearby_Returns_Places_Sorted_By_Distance()
    {
        var client = factory.CreateClient();

        var places = await client.GetFromJsonAsync<List<PlaceDto>>(
            $"/places?lat={Lat}&lng={Lng}&radiusKm=5");

        Assert.NotNull(places);
        Assert.NotEmpty(places);
        Assert.Equal("Parque Centenario", places[0].Name);
        Assert.All(places, p => Assert.InRange(p.DistanceMeters!.Value, 0, 5000));
        Assert.Equal(places.OrderBy(p => p.DistanceMeters).Select(p => p.Id), places.Select(p => p.Id));
    }

    [Fact]
    public async Task Get_Nearby_Excludes_Places_Outside_Radius()
    {
        var client = factory.CreateClient();

        var places = await client.GetFromJsonAsync<List<PlaceDto>>(
            $"/places?lat={Lat}&lng={Lng}&radiusKm=1");

        Assert.NotNull(places);
        Assert.Single(places);
    }

    [Fact]
    public async Task Get_Nearby_In_Mendoza_Returns_Only_Mendoza_Places()
    {
        var client = factory.CreateClient();

        // Plaza Independencia, Mendoza
        var places = await client.GetFromJsonAsync<List<PlaceDto>>(
            "/places?lat=-32.8894&lng=-68.8458&radiusKm=10");

        Assert.NotNull(places);
        Assert.Equal("Plaza Independencia", places[0].Name);
        Assert.Equal(10, places.Count);
        Assert.All(places, p => Assert.InRange(p.Latitude, -33.0, -32.8));
    }

    [Fact]
    public async Task Get_Nearby_Without_Coordinates_Returns_BadRequest()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/places");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_By_Id_Returns_Place()
    {
        var client = factory.CreateClient();
        var id = Guid.Parse("0b6c5f6e-0001-4000-8000-000000000002");

        var place = await client.GetFromJsonAsync<PlaceDto>($"/places/{id}");

        Assert.NotNull(place);
        Assert.Equal("Parque Centenario", place.Name);
        Assert.Equal(Lat, place.Latitude, 4);
    }

    [Fact]
    public async Task Get_By_Unknown_Id_Returns_NotFound()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync($"/places/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
