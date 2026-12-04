using System.Net;
using System.Net.Http.Json;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;

using RTSCore.Domain.Entities.Cities;
using RTSCore.Infrastructure.Persistence;
using RTSCore.WebApi.Controllers.Cities;

using static Tests.TestData;

namespace Tests.WebApi;

[Collection("TestCollection")]
public sealed class CityControllerIntegrationTests(TestFixture testFixture) : IAsyncLifetime
{
    [Fact]
    public async Task ConstructBuilding_ShouldReturnOK()
    {
        var faction = CreateFaction();
        var city = CreateCity(faction.CampaignId, factionType: faction.Type);

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Factions.Add(faction);
            context.Cities.Add(city);

            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();
        var request = new ConstructBuildingRequest(BuildingType.CultivatedField);

        var response = await client.PostAsJsonAsync($"api/city/{city.Id.Value}/buildings", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetConstructionOptions_ShouldReturnOK()
    {
        var city = CreateCity();

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Cities.Add(city);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();

        var response = await client.GetAsync($"api/city/{city.Id.Value}/construction-options");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetRecruitmentOptions_ShouldReturnOK()
    {
        var city = CreateCity();

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Cities.Add(city);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();

        var response = await client.GetAsync($"api/city/{city.Id.Value}/recruitment-options");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CancelConstruction_ShouldReturnNoContent()
    {
        var faction = CreateFaction();
        var city = CreateCity(faction.CampaignId, factionType: faction.Type);
        var buildingId = city.StartConstruction(CreateBuildingTemplate()).Value;

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Factions.Add(faction);
            context.Cities.Add(city);

            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();

        var response = await client.DeleteAsync($"api/city/{city.Id.Value}/buildings/{buildingId.Value}/construction");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public Task InitializeAsync() => testFixture.ResetDatabaseAsync();
}