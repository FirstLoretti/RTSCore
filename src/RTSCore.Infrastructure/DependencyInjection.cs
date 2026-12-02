using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using RTSCore.Application.Authentication;
using RTSCore.Application.Common;
using RTSCore.Application.Repositories;
using RTSCore.Infrastructure.Authentication;
using RTSCore.Infrastructure.Persistence;

namespace RTSCore.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        AddRepositories(services);

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        services.AddSingleton<IJwtTokenProvider, JwtTokenProvider>();
        services.AddSingleton<IRefreshTokenGenerator, RefreshTokenGenerator>();
        services.AddSingleton<IPasswordHasher, PasswordHasher>();

        return services;
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICampaignRepository, CampaignRepository>();
        services.AddScoped<IFactionRepository, FactionRepository>();
        services.AddScoped<ICityRepository, CityRepository>();
        services.AddScoped<IArmyRepository, ArmyRepository>();
        services.AddScoped<IDiplomacyRelationRepository, DiplomacyRelationRepository>();
        services.AddScoped<IDiplomacyOfferRepository, DiplomacyOfferRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
    }
}