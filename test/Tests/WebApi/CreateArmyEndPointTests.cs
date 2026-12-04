using System.Net;
using System.Net.Http.Json;

using FluentAssertions;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using RTSCore.Domain.Entities.Armies;
using RTSCore.Infrastructure.Persistence;
using RTSCore.WebApi.Controllers.Armies;

namespace Tests.WebApi;

[Collection("TestCollection")]
public sealed class CreateArmyEndPointTests(TestFixture testFixture) : IAsyncLifetime
{
    [Fact]
    public async Task CreateArmy_ShouldReturnUnauthorized_WhenNoTokenProvided()
    {
        var client = testFixture.CreateClient();
        var request = new CreateArmyRequest(Guid.NewGuid(), UnitType.Peasant);

        var response = await client.PostAsJsonAsync("api/army", request);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateArmy_ShouldReturnBadRequest_WhenRequestIsInvalid()
    {
        var client = testFixture.CreateAuthenticatedClient();
        var request = new CreateArmyRequest(Guid.Empty, UnitType.Militia);

        var response = await client.PostAsJsonAsync("api/army", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateArmy_ShouldReturnBadRequest_WhenInvalidEnumType()
    {
        var client = testFixture.CreateAuthenticatedClient();
        var request = new CreateArmyRequest(Guid.NewGuid(), (UnitType)999);

        var response = await client.PostAsJsonAsync("api/army", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateArmy_ShouldReturnNotFound_WhenCityDoesNotExist()
    {
        var client = testFixture.CreateAuthenticatedClient();
        var request = new CreateArmyRequest(Guid.NewGuid(), UnitType.Militia);

        var response = await client.PostAsJsonAsync("api/army", request);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateArmy_ShouldCreateInDbAndReturnOK()
    {
        var city = TestData.CreateCity();

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            context.Cities.Add(city);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient();
        var request = new CreateArmyRequest(city.Id.Value, UnitType.Peasant);

        var response = await client.PostAsJsonAsync("api/army", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var armyId = new ArmyId(await response.Content.ReadFromJsonAsync<Guid>());

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var dbArmy = await context.Armies
                .Include(a => a.Units)
                .AsNoTracking()
                .FirstAsync(a => a.Id == armyId);

            dbArmy.Units.Should().ContainSingle(u => u.Type == request.GeneralType);
            dbArmy.Faction.Should().Be(city.Faction);
        }
    }

    public Task InitializeAsync() => testFixture.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;
}