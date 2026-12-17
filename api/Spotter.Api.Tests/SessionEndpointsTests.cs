using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Spotter.Api.Domain;
using Spotter.Api.Features.Places;
using Spotter.Api.Features.Sessions;
using static Spotter.Api.Tests.TestHelpers;

namespace Spotter.Api.Tests;

public class SessionEndpointsTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    // Plaza Chile, Mendoza: not used by the demo data, so counts here are predictable per test.
    private static readonly Guid PlaceId = Guid.Parse("0b6c5f6e-0002-4000-8000-000000000007");

    private static CreateSessionRequest NewSession(int capacity = 4) => new(
        PlaceId,
        DisciplineId: 2,
        StartsAt: DateTimeOffset.UtcNow.AddDays(1),
        DurationMin: 60,
        Level: null,
        Capacity: capacity,
        Description: "Pull-ups and dips");

    private static async Task<SessionDetailDto> CreateAsync(HttpClient client, int capacity = 4)
    {
        var response = await client.PostAsJsonAsync("/sessions", NewSession(capacity), Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<SessionDetailDto>(Json))!;
    }

    [Fact]
    public async Task Create_Adds_Organizer_As_First_Participant()
    {
        var (client, user) = await factory.CreateUserClientAsync();

        var session = await CreateAsync(client);

        Assert.True(session.IsOrganizer);
        Assert.True(session.IsJoined);
        Assert.Equal(user.Id, Assert.Single(session.Participants).Id);
        Assert.Equal("Plaza Chile", session.PlaceName);
    }

    [Fact]
    public async Task Create_In_The_Past_Returns_BadRequest()
    {
        var (client, _) = await factory.CreateUserClientAsync();

        var response = await client.PostAsJsonAsync(
            "/sessions",
            NewSession() with { StartsAt = DateTimeOffset.UtcNow.AddHours(-1) },
            Json);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Sessions_Require_Login()
    {
        var response = await factory.CreateClient().PostAsJsonAsync("/sessions", NewSession(), Json);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Join_Fills_Spots_And_Rejects_When_Full()
    {
        var (organizer, _) = await factory.CreateUserClientAsync();
        var session = await CreateAsync(organizer, capacity: 2);
        var (second, _) = await factory.CreateUserClientAsync();
        var (third, _) = await factory.CreateUserClientAsync();

        var joined = await second.PostAsync($"/sessions/{session.Id}/join", null);
        var rejected = await third.PostAsync($"/sessions/{session.Id}/join", null);

        Assert.Equal(HttpStatusCode.OK, joined.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, rejected.StatusCode);
    }

    [Fact]
    public async Task Concurrent_Joins_Never_Exceed_Capacity()
    {
        var (organizer, _) = await factory.CreateUserClientAsync();
        var session = await CreateAsync(organizer, capacity: 3);
        var clients = await Task.WhenAll(Enumerable.Range(0, 6).Select(_ => factory.CreateUserClientAsync()));

        var responses = await Task.WhenAll(clients.Select(c => c.Client.PostAsync($"/sessions/{session.Id}/join", null)));

        Assert.Equal(2, responses.Count(r => r.StatusCode == HttpStatusCode.OK));
        var detail = await organizer.GetFromJsonAsync<SessionDetailDto>($"/sessions/{session.Id}", Json);
        Assert.Equal(3, detail!.Participants.Length);
    }

    [Fact]
    public async Task Leave_Removes_Participant_But_Organizer_Cannot_Leave()
    {
        var (organizer, _) = await factory.CreateUserClientAsync();
        var session = await CreateAsync(organizer);
        var (member, _) = await factory.CreateUserClientAsync();
        await member.PostAsync($"/sessions/{session.Id}/join", null);

        var left = await member.DeleteAsync($"/sessions/{session.Id}/join");
        var organizerLeft = await organizer.DeleteAsync($"/sessions/{session.Id}/join");

        Assert.Equal(HttpStatusCode.OK, left.StatusCode);
        Assert.False((await left.Content.ReadFromJsonAsync<SessionDetailDto>(Json))!.IsJoined);
        Assert.Equal(HttpStatusCode.Conflict, organizerLeft.StatusCode);
    }

    [Fact]
    public async Task Only_Organizer_Can_Cancel_And_Cancelled_Sessions_Disappear()
    {
        var (organizer, _) = await factory.CreateUserClientAsync();
        var session = await CreateAsync(organizer);
        var (other, _) = await factory.CreateUserClientAsync();

        var forbidden = await other.DeleteAsync($"/sessions/{session.Id}");
        var cancelled = await organizer.DeleteAsync($"/sessions/{session.Id}");
        var mine = await organizer.GetFromJsonAsync<List<SessionSummaryDto>>("/me/sessions", Json);
        var joinAfterCancel = await other.PostAsync($"/sessions/{session.Id}/join", null);

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, cancelled.StatusCode);
        Assert.DoesNotContain(mine!, s => s.Id == session.Id);
        Assert.Equal(HttpStatusCode.Conflict, joinAfterCancel.StatusCode);
    }

    [Fact]
    public async Task My_Sessions_And_Place_Sessions_List_Upcoming_Sessions()
    {
        var (organizer, _) = await factory.CreateUserClientAsync();
        var session = await CreateAsync(organizer);
        var (member, _) = await factory.CreateUserClientAsync();
        await member.PostAsync($"/sessions/{session.Id}/join", null);

        var mine = await member.GetFromJsonAsync<List<SessionSummaryDto>>("/me/sessions", Json);
        var atPlace = await member.GetFromJsonAsync<List<SessionSummaryDto>>($"/places/{PlaceId}/sessions", Json);

        var summary = Assert.Single(mine!);
        Assert.Equal(2, summary.ParticipantCount);
        Assert.True(summary.IsJoined);
        Assert.False(summary.IsOrganizer);
        Assert.Contains(atPlace!, s => s.Id == session.Id);
    }

    [Fact]
    public async Task Place_People_Lists_Others_With_Match_Info()
    {
        // Calisthenics (2) + Running (3) vs. Calisthenics (2) + Yoga (6), same level.
        var (organizer, organizerUser) = await factory.CreateUserClientAsync(Level.Advanced, [2, 3], "Ana Organizer");
        var session = await CreateAsync(organizer);
        var (me, meUser) = await factory.CreateUserClientAsync(Level.Advanced, [2, 6]);
        await me.PostAsync($"/sessions/{session.Id}/join", null);

        var people = await me.GetFromJsonAsync<List<PlacePersonDto>>($"/places/{PlaceId}/people", Json);

        Assert.DoesNotContain(people!, p => p.Id == meUser.Id);
        var ana = Assert.Single(people!, p => p.Id == organizerUser.Id);
        Assert.True(ana.SameLevel);
        Assert.Equal(["Calisthenics"], ana.SharedDisciplines);
        Assert.Equal(1, ana.SessionCount);
    }
}
