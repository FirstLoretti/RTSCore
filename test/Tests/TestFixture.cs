using System.Net.Http.Headers;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using Npgsql;

using Respawn;

using RTSCore.Application;
using RTSCore.Application.Authentication;
using RTSCore.Domain.Entities.Users;
using RTSCore.Infrastructure.Persistence;

using Testcontainers.PostgreSql;

namespace Tests;

public sealed class TestFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    public IServiceProvider ServiceProvider => Services;

    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:15-alpine")
        .WithDatabase("test_db")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    private Respawner _respawner = null!;
    private NpgsqlConnection _connection = null!;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();

        using (var scope = Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await context.Database.EnsureCreatedAsync();
        }

        _connection = new NpgsqlConnection(_container.GetConnectionString());
        await _connection.OpenAsync();

        _respawner = await Respawner.CreateAsync(_connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public"]
        });
    }

    public HttpClient CreateAuthenticatedClient(User? user = null)
    {
        var client = CreateClient();

        using var scope = Services.CreateScope();
        var tokenProvider = scope.ServiceProvider.GetRequiredService<IJwtTokenProvider>();
        var token = tokenProvider.GenerateToken(user ?? new User("testName", "testHash"));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return client;
    }

    public async Task ResetDatabaseAsync() => await _respawner.ResetAsync(_connection);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();

            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(_container.GetConnectionString()));
            services.AddGameConfigurations(TestData.GameConfigurations);
        });
    }

    public new async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
        await _container.StopAsync();
        await _container.DisposeAsync();
        await base.DisposeAsync();
    }
}