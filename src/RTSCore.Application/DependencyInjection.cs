using FluentValidation;

using Microsoft.Extensions.DependencyInjection;

using RTSCore.Application.Common.Behaviors;
using RTSCore.Domain.AI;
using RTSCore.Domain.AI.Construction;
using RTSCore.Domain.AI.Personality;
using RTSCore.Domain.AI.Recruitment;
using RTSCore.Domain.Configurations;
using RTSCore.Domain.Configurations.Armies;
using RTSCore.Domain.Configurations.Cities;
using RTSCore.Domain.Configurations.Factions;
using RTSCore.Domain.Entities.Armies;
using RTSCore.Domain.Entities.Armies.Combat;

namespace RTSCore.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services, GameConfigurations configs)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidatorBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        services.AddSingleton<AiConstructor>();
        services.AddSingleton<AiRecruiter>();
        services.AddSingleton<AiTurnOrchestrator>();
        services.AddSingleton<AutoBattleCalculator>();
        services.AddSingleton<UnitStatsCalculator>();

        AddGameConfigurations(services, configs);

        return services;
    }

    internal static IServiceCollection AddGameConfigurations(this IServiceCollection services, GameConfigurations configs)
    {
        services.AddSingleton(configs);

        services.AddSingleton(new UnitCatalog(configs.Units));
        services.AddSingleton(new FactionCatalog(configs.Factions));
        services.AddSingleton(new BuildingCatalog(configs.Buildings));
        services.AddSingleton(new CityCatalog(configs.Cities));
        services.AddSingleton(new AiCatalog(configs.AiPersonalities));

        services.AddSingleton(configs.WorldConfiguration);
        services.AddSingleton(configs.Movement);
        services.AddSingleton(configs.Diplomacy);
        services.AddSingleton(configs.AutoBattle);
        services.AddSingleton(configs.UnitConfiguration);
        services.AddSingleton(configs.CityConfiguration);

        return services;
    }
}