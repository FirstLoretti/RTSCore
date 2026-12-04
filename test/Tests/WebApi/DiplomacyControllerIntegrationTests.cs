using System.Net;
using System.Net.Http.Json;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;

using RTSCore.Domain.Entities.Campaigns;
using RTSCore.Infrastructure.Persistence;
using RTSCore.WebApi.Controllers.Diplomacy;

using static Tests.TestData;

namespace Tests.WebApi;

[Collection("TestCollection")]
public sealed class DiplomacyControllerIntegrationTests(TestFixture testFixture) : IAsyncLifetime
{
    [Fact]
    public async Task GetInboxOffers_ShouldReturnOK()
    {
        var faction = CreateFaction();
        var campaign = new Campaign(CampaignId.New(), [faction.Type], [faction.Type]);

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Factions.Add(faction);
            context.Campaigns.Add(campaign);

            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();

        var response = await client.GetAsync($"api/diplomacy/{campaign.Id.Value}/inbox?faction={faction.Type}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task AcceptOffer_ShouldReturnNoContent()
    {
        var offer = CreateDiplomacyOffer();
        var relation = CreateDiplomacyRelation(offer.CampaignId, offer.Initiator, offer.Target);

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.DiplomacyRelations.Add(relation);
            context.DiplomacyOffers.Add(offer);

            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();

        var response = await client.PatchAsync($"api/diplomacy/offers/{offer.Id.Value}/accept", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task RejectOffer_ShouldReturnNoContent()
    {
        var offer = CreateDiplomacyOffer();

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.DiplomacyOffers.Add(offer);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();

        var response = await client.PatchAsync($"api/diplomacy/offers/{offer.Id.Value}/reject", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task SendPeaceOffer_ShouldReturnOK()
    {
        var relation = CreateDiplomacyRelation();
        relation.DeclareWar(standingPenalty: 0);

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.DiplomacyRelations.Add(relation);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();
        var request = new SendOfferRequest(relation.FactionA, relation.FactionB);

        var response = await client.PostAsJsonAsync($"api/diplomacy/{relation.CampaignId.Value}/offers/peace", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task SendTradeOffer_ShouldReturnOK()
    {
        var relation = CreateDiplomacyRelation();

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.DiplomacyRelations.Add(relation);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();
        var request = new SendOfferRequest(relation.FactionA, relation.FactionB);

        var response = await client.PostAsJsonAsync($"api/diplomacy/{relation.CampaignId.Value}/offers/trade", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeclareWar_ShouldReturnNoContent()
    {
        var relation = CreateDiplomacyRelation();

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.DiplomacyRelations.Add(relation);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();
        var request = new SendOfferRequest(relation.FactionA, relation.FactionB);

        var response = await client.PatchAsJsonAsync($"api/diplomacy/{relation.CampaignId.Value}/war", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public Task InitializeAsync() => testFixture.ResetDatabaseAsync();
}