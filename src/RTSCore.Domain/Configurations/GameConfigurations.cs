using RTSCore.Domain.AI.Personality;
using RTSCore.Domain.Configurations.Armies;
using RTSCore.Domain.Configurations.Armies.Combat;
using RTSCore.Domain.Configurations.Cities;
using RTSCore.Domain.Configurations.Diplomacy;
using RTSCore.Domain.Configurations.Factions;
using RTSCore.Domain.Configurations.World;

namespace RTSCore.Domain.Configurations;

public sealed class GameConfigurations
{
    public required IReadOnlyCollection<UnitTemplate> Units { get; init; }
    public required IReadOnlyCollection<FactionTemplate> Factions { get; init; }
    public required IReadOnlyCollection<BuildingTemplate> Buildings { get; init; }
    public required IReadOnlyCollection<CityTemplate> Cities { get; init; }
    public required IReadOnlyCollection<AiPersonality> AiPersonalities { get; init; }

    public required WorldConfiguration WorldConfiguration { get; init; }
    public required MovementConfiguration Movement { get; init; }
    public required DiplomacyConfiguration Diplomacy { get; init; }
    public required AutoBattleConfiguration AutoBattle { get; init; }
    public required UnitConfiguration UnitConfiguration { get; init; }
    public required CityConfiguration CityConfiguration { get; init; }
}