using System.Numerics;

using RTSCore.Domain.Entities.Armies;

namespace RTSCore.Domain.Configurations.Armies;

public sealed record ArmyPreset(
    FactionType Faction,
    UnitType General,
    IReadOnlyCollection<UnitType> Units,
    Vector2 Coordinates
);