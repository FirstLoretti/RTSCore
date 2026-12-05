using System.Net;
using System.Net.Http.Json;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;

using RTSCore.Domain;
using RTSCore.Domain.AI;
using RTSCore.Domain.AI.Personality;
using RTSCore.Domain.Entities.Campaigns;
using RTSCore.Infrastructure.Persistence;
using RTSCore.WebApi.Controllers.Lifecycle;

namespace Tests.WebApi;

[Collection("TestCollection")]
public sealed class CampaignControllerIntegrationTests(TestFixture testFixture) : IAsyncLifetime
{
    [Fact]
    public async Task Start_ShouldReturnOK()
    {
        var client = testFixture.CreateAuthenticatedClient();
        var request = new StartCampaignRequest([FactionType.England, FactionType.France]);

        var response = await client.PostAsJsonAsync("api/campaign/start", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData(new[] { FactionType.England })]
    [InlineData(new[] { FactionType.England, FactionType.France })]
    public async Task EndTurn_ShouldReturnNoContent(FactionType[] playersFactions)
    {
        var client = testFixture.CreateAuthenticatedClient();
        var startCampaignRequest = new StartCampaignRequest(playersFactions);

        var startResponse = await client.PostAsJsonAsync("api/campaign/start", startCampaignRequest);
        var campaignId = new CampaignId(await startResponse.Content.ReadFromJsonAsync<Guid>());

        var request = new EndTurnRequest(playersFactions[0]);

        var response = await client.PostAsJsonAsync($"api/campaign/{campaignId.Value}/end-turn", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public Task InitializeAsync() => testFixture.ResetDatabaseAsync();
}