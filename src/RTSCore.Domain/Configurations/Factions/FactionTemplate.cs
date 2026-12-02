using RTSCore.Domain.AI.Personality;
using RTSCore.Domain.Configurations.Armies;
using RTSCore.Domain.Configurations.Cities;

namespace RTSCore.Domain.Configurations.Factions;

public sealed record FactionTemplate(
    FactionType Type,
    string DisplayName,
    int Gold,
    IReadOnlyCollection<CityPreset> CityPresets,
    IReadOnlyCollection<ArmyPreset> ArmyPresets,
    AiPersonalityType AiPersonalityType
);