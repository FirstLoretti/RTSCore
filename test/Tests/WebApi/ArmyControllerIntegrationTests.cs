using System.Net;
using System.Net.Http.Json;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;

using RTSCore.Domain.Entities.Armies;
using RTSCore.Domain.Entities.Cities;
using RTSCore.Infrastructure.Persistence;
using RTSCore.WebApi.Controllers.Armies;

using static Tests.TestData;

namespace Tests.WebApi;

[Collection("TestCollection")]
public sealed class ArmyControllerIntegrationTests(TestFixture testFixture) : IAsyncLifetime
{
    [Fact]
    public async Task RecruitUnit_ShouldReturnOK()
    {
        var faction = CreateFaction();
        var city = CreateCity(faction.CampaignId, factionType: faction.Type);
        city.ConstructInstantly(CreateBuildingTemplate() with { Type = BuildingType.ReqruitBarrack });
        var army = CreateArmy(faction.CampaignId, factionType: faction.Type);

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Factions.Add(faction);
            context.Cities.Add(city);
            context.Armies.Add(army);

            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();
        var request = new RecruitUnitRequest(UnitType.Peasant, city.Id.Value);

        var response = await client.PostAsJsonAsync($"api/army/{army.Id.Value}/units", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Move_ShouldReturnNoContent()
    {
        var army = CreateArmy();
        army.RestoreMovementPoints(MovementConfiguration);

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Armies.Add(army);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();
        var request = new MoveArmyRequest(1f, 1f);

        var response = await client.PatchAsJsonAsync($"api/army/{army.Id.Value}/position", request);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DisbandUnit_ShouldReturnNoContent()
    {
        var army = CreateArmy();
        var unitId = army.AddReadyUnit(CreateUnitTemplate(maxHealth: 1)).Value;

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            context.Armies.Add(army);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();

        var response = await client.DeleteAsync($"api/army/{army.Id.Value}/units/{unitId.Value}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task CancelRecruitmentUnit_ShouldReturnNoContent()
    {
        var faction = CreateFaction();
        var army = CreateArmy(faction.CampaignId, factionType: faction.Type);
        var unitId = army.RecruitUnit(CreateUnitTemplate(maxHealth: 1)).Value;

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Factions.Add(faction);
            context.Armies.Add(army);

            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();

        var response = await client.DeleteAsync($"api/army/{army.Id.Value}/units/{unitId.Value}/recruitment");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public Task InitializeAsync() => testFixture.ResetDatabaseAsync();
}