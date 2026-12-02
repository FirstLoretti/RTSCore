using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

using Npgsql;

using Respawn;

using RTSCore.Application;
using RTSCore.Application.Authentication;
using RTSCore.Application.Campaign.Lifecycle;
using RTSCore.Application.Common;
using RTSCore.Application.Repositories;
using RTSCore.Domain.AI;
using RTSCore.Domain.AI.Construction;
using RTSCore.Domain.AI.Recruitment;
using RTSCore.Domain.Entities.Armies;
using RTSCore.Domain.Entities.Armies.Combat;
using RTSCore.Infrastructure.Authentication;
using RTSCore.Infrastructure.Persistence;

using Testcontainers.PostgreSql;

namespace Tests.Application;

public sealed class TestFixture : IAsyncLifetime
{
    public IServiceProvider ServiceProvider { get; private set; } = null!;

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

        var services = new ServiceCollection();
        var connectionString = _container.GetConnectionString();

        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
        services.AddLogging();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(StartCampaignCommanHandler).Assembly));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDiplomacyOfferRepository, DiplomacyOfferRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IRefreshTokenGenerator, RefreshTokenGenerator>();
        services.AddScoped<IJwtTokenProvider, JwtTokenProvider>();
        services.AddApplicationLayer(TestData.GameConfigurations);
        var jwtSettings = new JwtSettings
        {
            Secret = "1000aSS+FFFFvZA...nrP122222-1Urg-vpppnoxmdkbplfkgob,z",
            Issuer = "TBStrategyServer",
            Audience = "TBStrategyPlayer",
            ExpiryInMinutes = 60
        };
        services.AddSingleton(Options.Create(jwtSettings));

        ServiceProvider = services.BuildServiceProvider();

        using (var scope = ServiceProvider.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await context.Database.EnsureCreatedAsync();
        }

        _connection = new NpgsqlConnection(connectionString);
        await _connection.OpenAsync();

        _respawner = await Respawner.CreateAsync(_connection, new RespawnerOptions
        {
            DbAdapter = DbAdapter.Postgres,
            SchemasToInclude = ["public"]
        });
    }

    public async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
        await _container.StopAsync();
        await _container.DisposeAsync();
    }

    public async Task ResetDatabaseAsync() => await _respawner.ResetAsync(_connection);
}