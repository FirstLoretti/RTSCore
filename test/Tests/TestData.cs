using System.Collections.Frozen;
using System.Numerics;

using RTSCore.Domain;
using RTSCore.Domain.AI.Construction;
using RTSCore.Domain.AI.Diplomacy;
using RTSCore.Domain.AI.Personality;
using RTSCore.Domain.AI.Recruitment;
using RTSCore.Domain.Configurations;
using RTSCore.Domain.Configurations.Armies;
using RTSCore.Domain.Configurations.Armies.Combat;
using RTSCore.Domain.Configurations.Cities;
using RTSCore.Domain.Configurations.Diplomacy;
using RTSCore.Domain.Configurations.Factions;
using RTSCore.Domain.Configurations.World;
using RTSCore.Domain.Entities.Armies;
using RTSCore.Domain.Entities.Campaigns;
using RTSCore.Domain.Entities.Cities;
using RTSCore.Domain.Entities.Diplomacy;
using RTSCore.Domain.Entities.Factions;
using RTSCore.Domain.Entities.Users;

namespace Tests;

public static class TestData
{
    public static UnitTemplate CreateUnitTemplate(int maxHealth) => new()
    {
        MaxHealth = maxHealth,
        AiUtility = 1,
        Armor = 1,
        Category = UnitCategory.Infantry,
        Cost = 1,
        Damage = 1,
        DamageGrowthRate = 1f,
        DisplayName = "Peasant",
        ExpKillReward = 1,
        HealthGrowthRate = 1f,
        ProductionCategory = ProductionCategory.Military,
        RequiredBuilding = BuildingType.ReqruitBarrack,
        Speed = 1,
        TurnsToRecruit = 1,
        Type = UnitType.Peasant
    };

    private static readonly List<UnitTemplate> Units = [
        CreateUnitTemplate(maxHealth: 100) with
            {
                Type = UnitType.Peasant,
                Category = UnitCategory.Infantry,
                RequiredBuilding = BuildingType.ReqruitBarrack,
                Cost = 50
            },
            CreateUnitTemplate(maxHealth: 100) with
            {
                Type = UnitType.MilitiaArcher,
                Category = UnitCategory.RangeInfantry,
                RequiredBuilding = BuildingType.MilitiaBarrack,
                Cost = 100
            }
    ];

    public static UnitCatalog UnitCatalog { get; } = new(Units);

    public static UnitStatsWeights UnitStatsWeights { get; } = new(Damage: 1f, Health: 1f);

    public static UnitConfiguration UnitConfiguration { get; } = new([0, 1, 2], UnitStatsWeights);

    public static MovementConfiguration MovementConfiguration { get; } = new(BaseUnitDistanceCost: 10, MaxMovementPoints: 100);

    public static Unit CreateUnit(UnitTemplate template) =>
        Unit.CreateTraining(CampaignId.Empty, FactionType.England, template, ArmyId.Empty);

    public static Army CreateArmy(
        CampaignId? campaignId = null,
        FactionType? factionType = null,
        Vector2? coordinates = null,
        UnitTemplate? unitTemplate = null
    ) => Army.Create(
        campaignId ?? CampaignId.New(),
        factionType ?? FactionType.England,
        coordinates ?? Vector2.Zero,
        unitTemplate ?? CreateUnitTemplate(maxHealth: 100)
    );

    public static BuildingTemplate CreateBuildingTemplate() => new()
    {
        AiUtility = 1,
        AllowedCityTypes = [CityType.Settlement, CityType.Village],
        Cost = 1,
        DisplayName = "Reqruit Barrack",
        ProductionCategory = ProductionCategory.Military,
        TurnsToConstruct = 1,
        Type = BuildingType.ReqruitBarrack,
        Effects = [],
        Garrison = FrozenDictionary<UnitType, int>.Empty,
        RequiredBuildings = []
    };

    public static CityTemplate CreateCityTemplate() => new(
        CityType.Settlement,
        "Settlement",
        StartingPopulation: 1,
        PopulationForUpgrade: 2,
        ConstructableBuildings:
        [
            BuildingType.ReqruitBarrack,
            BuildingType.MilitiaBarrack,
            BuildingType.Market,
            BuildingType.BigMarket,
            BuildingType.CultivatedField,
            BuildingType.CultivatedFieldComplex
        ]
    );

    public static CityConfiguration CityConfiguration { get; } = new(GrowthRate: 1f, TaxPerCitizen: 1f);

    public static Building CreateBuilding(BuildingTemplate template) =>
        Building.CreateUnderConstruction(CampaignId.New(), template, FactionType.England, CityId.Empty);

    public static City CreateCity(
        CampaignId? campaignId = null,
        CityTemplate? template = null,
        FactionType? factionType = null,
        Vector2? coordinates = null) =>
        City.Create(
            campaignId ?? CampaignId.New(),
            template ?? CreateCityTemplate(),
            factionType ?? FactionType.England,
            coordinates ?? Vector2.Zero
        );

    private static IReadOnlyList<CityPreset> EnglandCityPresets { get; } =
    [
        new(CityType.Settlement,"York", Vector2.One, [BuildingType.Market]),
    ];
    private static IReadOnlyList<ArmyPreset> EnglandArmyPresets { get; } =
    [
        new(FactionType.England, UnitType.Peasant, [UnitType.Peasant], Vector2.One)
    ];

    private static IReadOnlyList<CityPreset> FranceCityPresets { get; } =
    [
        new(CityType.Settlement, "Paris", new (2f,2f), [BuildingType.ReqruitBarrack]),
    ];
    private static IReadOnlyList<ArmyPreset> FranceArmyPresets { get; } =
    [
        new(FactionType.England, UnitType.Peasant,[UnitType.Peasant], new (2f,2f))
    ];

    private static IReadOnlyList<CityPreset> SpainCityPresets { get; } =
    [
        new(CityType.Village, "Madrid", new(3f, 3f), []),
        new(CityType.Village, "Seville", new(4f, 4f), [BuildingType.CultivatedField])
    ];
    private static IReadOnlyList<ArmyPreset> SpainArmyPresets { get; } =
    [
        new(FactionType.England, UnitType.Peasant,[UnitType.Peasant], new Vector2(5f,5f))
    ];

    private static readonly List<FactionTemplate> Factions = [
        new(FactionType.England, "England", 1000, EnglandCityPresets, EnglandArmyPresets, AiPersonalityType.Conqueror),
        new(FactionType.France, "France", 1000, FranceCityPresets, FranceArmyPresets, AiPersonalityType.Conqueror),
        new(FactionType.Spain, "Spain", 1000, SpainCityPresets, SpainArmyPresets, AiPersonalityType.Defender)
    ];

    public static FactionCatalog FactionCatalog { get; } = new(Factions);

    private static readonly List<CityTemplate> Cities = [
        CreateCityTemplate() with {Type = CityType.Village},
        CreateCityTemplate() with {Type = CityType.Settlement}
    ];

    public static CityCatalog CityCatalog { get; } = new(Cities);

    private static readonly List<BuildingTemplate> Buildings = [
         CreateBuildingTemplate() with
            {
                TurnsToConstruct = 1,
                Type = BuildingType.ReqruitBarrack
            },
            CreateBuildingTemplate() with
            {
                TurnsToConstruct = 1,
                Type = BuildingType.MilitiaBarrack,
                RequiredBuildings = [BuildingType.ReqruitBarrack]
            },
            CreateBuildingTemplate() with
            {
                TurnsToConstruct = 1,
                Type = BuildingType.Market,
                Effects = [new(BuildingEffectType.GoldIncome, 1000)]
            },
            CreateBuildingTemplate() with
            {
                TurnsToConstruct = 1,
                Type = BuildingType.BigMarket,
                RequiredBuildings = [BuildingType.Market],
                Effects = [new(BuildingEffectType.GoldIncome, 2000)]
            },
            CreateBuildingTemplate() with
            {
                TurnsToConstruct = 1,
                Type = BuildingType.CultivatedField,
                Effects = [new(BuildingEffectType.PopulationGrowth, 0.25f)]
            },
            CreateBuildingTemplate() with
            {
                TurnsToConstruct = 1,
                Type = BuildingType.CultivatedFieldComplex,
                RequiredBuildings = [BuildingType.CultivatedField],
                Effects = [new(BuildingEffectType.PopulationGrowth, 0.5f)]
            }
    ];

    public static BuildingCatalog BuildingCatalog { get; } = new(Buildings);

    public static DiplomacyRelation CreateDiplomacyRelation(
        CampaignId? campaignId = null,
        FactionType? factionA = null,
        FactionType? factionB = null,
        int? standing = null
    ) => new(
        campaignId ?? CampaignId.New(),
        factionA ?? FactionType.England,
        factionB ?? FactionType.France,
        standing ?? DiplomacyConfig.InitialStanding
    );

    public static DiplomacyOffer CreateDiplomacyOffer(
        CampaignId? campaignId = null,
        FactionType? initiator = null,
        FactionType? target = null,
        OfferType? offerType = null
    ) => new(
        campaignId ?? CampaignId.New(),
        initiator ?? FactionType.England,
        target ?? FactionType.France,
        offerType ?? OfferType.TradeAgreement
    );

    public static DiplomacyConfiguration DiplomacyConfig { get; } = new()
    {
        InitialStanding = 0,
        AcceptPeaceOfferBonus = 1,
        AcceptTradeOfferBonus = 1,
        CancelTradePenalty = -1,
        DeclareWarPenalty = -1,
    };

    public static FactionTemplate FactionTemplate { get; } = new(
        FactionType.England,
        "England",
        1000,
        CityPresets: [],
        ArmyPresets: [],
        AiPersonalityType.Conqueror
    );

    public static Faction CreateFaction(CampaignId? campaignId = null, FactionTemplate? template = null) =>
        new(campaignId ?? CampaignId.New(), template ?? FactionTemplate);

    public static AiBudgetWeights AiBudgetWeights { get; } = new(Construction: 0.5f, Recruitment: 0.5f);
    public static AiUnitWeights AiUnitWeights { get; } = new(InfantryMultiplier: 1f, RangeInfantryMultiplier: 1f);
    public static AiBuildingWeights AiBuildingWeights { get; } = new(EconomicMultiplier: 1f, MilitaryMultiplier: 1f);
    public static AiDiplomacyWeights AiDiplomacyWeights { get; } = new(1f, 1f, 50f, 1f, 1f, 50f, 1, 1f, 1f, 50f);

    public static AiPersonality AiPersonality { get; } = new(
        AiPersonalityType.Conqueror,
        AiBudgetWeights,
        AiUnitWeights,
        AiBuildingWeights,
        AiDiplomacyWeights
    );

    public static FactionContext AiFactionContext { get; } = new(
        FactionType.England,
        Gold: 1,
        CitiesCount: 1,
        MilitaryPower: 1
    );

    public static AiDiplomacyContext AiDiplomacyContext { get; } = new(
        AiFactionContext,
        AiPersonality,
        AnotherFactions: [
            AiFactionContext with { FactionType = FactionType.France },
            AiFactionContext with { FactionType = FactionType.Spain }
        ],
        FactionRelations: [],
        IncomingOffers: []
    );

    private static readonly List<AiPersonality> AiPersonalities = [
        AiPersonality with {Type = AiPersonalityType.Conqueror, UnitWeights = new AiUnitWeights(2f, 1f)},
        AiPersonality with {Type = AiPersonalityType.Defender, UnitWeights = new AiUnitWeights(1f, 2f)},
    ];

    public static AiCatalog AiCatalog { get; } = new(AiPersonalities);

    public static ProductionOption<TType> CreateProductionOption<TType>(TType type) where TType : Enum
        => new(
            DisplayName: "",
            Type: type,
            Cost: 1,
            TurnsToConstruct: 1,
            ProductionCategory: ProductionCategory.Military,
            AiUtility: 1
        );

    public static WorldConfiguration WorldConfiguration { get; } = new(0f, 100f, 0f, 100f);

    public static AutoBattleConfiguration AutoBattleConfiguration { get; } = new(0.5f, 1f, 0.5f);

    public static RefreshToken CreateRefreshToken(
        UserId? userId = null,
        string? token = null,
        DateTime? expiryTime = null
    ) => new(userId ?? UserId.New(), token ?? "token", expiryTime ?? DateTime.UtcNow.AddDays(1));

    public static User CreateUser(
        string? name = null,
        string? passwordHash = null
    ) => new(name ?? "testName", passwordHash ?? "testHash");

    public static readonly GameConfigurations GameConfigurations = new()
    {
        AiPersonalities = AiPersonalities,
        AutoBattle = AutoBattleConfiguration,
        Buildings = Buildings,
        Cities = Cities,
        CityConfiguration = CityConfiguration,
        Diplomacy = DiplomacyConfig,
        Factions = Factions,
        Movement = MovementConfiguration,
        UnitConfiguration = UnitConfiguration,
        Units = Units,
        WorldConfiguration = WorldConfiguration
    };
}