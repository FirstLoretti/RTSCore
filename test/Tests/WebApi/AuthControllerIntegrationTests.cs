using System.Net;
using System.Net.Http.Json;

using FluentAssertions;

using Microsoft.Extensions.DependencyInjection;

using RTSCore.Application.Authentication;
using RTSCore.Application.Common;
using RTSCore.Domain.Entities.Users;
using RTSCore.Infrastructure.Persistence;
using RTSCore.WebApi.Controllers.Authentication;

namespace Tests.WebApi;

[Collection("TestCollection")]
public sealed class AuthControllerIntegrationTests(TestFixture testFixture) : IAsyncLifetime
{
    [Fact]
    public async Task Register_ShouldReturnOK()
    {
        var client = testFixture.CreateClient();
        var request = new RegisterUserRequest("TestName", "TestPass");

        var response = await client.PostAsJsonAsync("api/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Login_ShouldReturnOK()
    {
        User user;
        var password = "TestPassword";

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

            var hash = hasher.Hash(password);
            user = TestData.CreateUser(passwordHash: hash);

            context.Users.Add(user);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateClient();
        var request = new LoginUserRequest(user.Name, password);

        var response = await client.PostAsJsonAsync("api/auth/login", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Refresh_ShouldReturnOK()
    {
        var user = TestData.CreateUser();
        string refreshToken;

        using (var scope = testFixture.ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var tokenGenerator = scope.ServiceProvider.GetRequiredService<IRefreshTokenGenerator>();

            refreshToken = tokenGenerator.Generate();
            var tokenEntity = new RefreshToken(user.Id, refreshToken, DateTime.UtcNow.AddDays(1));

            context.Users.Add(user);
            context.RefreshTokens.Add(tokenEntity);
            await context.SaveChangesAsync();
        }

        var client = testFixture.CreateAuthenticatedClient(user);
        var accessToken = client.DefaultRequestHeaders.Authorization!.Parameter!;
        var request = new RefreshTokensRequest(accessToken, refreshToken);

        var response = await client.PostAsJsonAsync("api/auth/refresh", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Logout_ShouldReturnNoContent()
    {
        var user = TestData.CreateUser();
        var client = testFixture.CreateAuthenticatedClient(user);

        var response = await client.PostAsync("api/auth/logout", null);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    public Task DisposeAsync() => Task.CompletedTask;

    public Task InitializeAsync() => testFixture.ResetDatabaseAsync();
}