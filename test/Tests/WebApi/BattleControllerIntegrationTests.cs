using System.Net;
using System.Net.Http.Json;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;

using RTSCore.Domain;
using RTSCore.Infrastructure.Persistence;
using RTSCore.WebApi.Controllers.AutoBattle;

namespace Tests.WebApi;

[Collection("TestCollection")]
public sealed class BattleControllerIntegrationTests(TestFixture testFixture) : IAsyncLifetime
{
    [Fact]
    public async Task Calculate_ShouldReturnOK()
    {
        var army1 = TestData.CreateArmy(factionType: FactionType.England);
        var army2 = TestData.CreateArmy(army1.CampaignId, factionType: FactionType.France);

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Armies.AddRange([army1, army2]);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();
        var request = new StartAutoBattleRequest(army1.Id.Value, army2.Id.Value);

        var response = await client.PostAsJsonAsync("api/battle/calculate", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    public Task DisposeAsync() => Task.CompletedTask;


    public Task InitializeAsync() => testFixture.ResetDatabaseAsync();
}