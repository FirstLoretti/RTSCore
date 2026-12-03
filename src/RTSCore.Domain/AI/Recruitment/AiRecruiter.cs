using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Runtime.CompilerServices;

using RTSCore.Domain.AI.Personality;
using RTSCore.Domain.Configurations.Armies;
using RTSCore.Domain.Entities.Armies;
using RTSCore.Domain.Entities.Cities;
using RTSCore.Domain.Entities.Factions;


namespace RTSCore.Domain.AI.Recruitment;

public sealed class AiRecruiter
{
    public ImmutableArray<ProductionOption<UnitType>> GetUnits(AiPersonalityType personality) =>
        _unitsByPersonality[personality];

    private readonly UnitCatalog _unitCatalog;
    private readonly FrozenDictionary<AiPersonalityType, ImmutableArray<ProductionOption<UnitType>>> _unitsByPersonality;
    private readonly FrozenDictionary<AiPersonalityType, AiBudgetWeights> _budgetByPersonality;

    public AiRecruiter(UnitCatalog unitCatalog, AiCatalog aiCatalog)
    {
        _unitCatalog = unitCatalog;

        var unitsDic = new Dictionary<AiPersonalityType, ImmutableArray<ProductionOption<UnitType>>>();
        var weightsDic = new Dictionary<AiPersonalityType, AiBudgetWeights>();

        foreach (var personality in aiCatalog.AllPersonalities)
        {
            var units = new List<ProductionOption<UnitType>>();

            foreach (var template in unitCatalog.AllTemplates)
            {
                var unit = EvaluateUnitUtility(template, personality);
                if (unit.AiUtility > 0)
                {
                    units.Add(unit);
                }
            }

            unitsDic[personality.Type] = [.. units.OrderByDescending(u => u.AiUtility)];
            weightsDic[personality.Type] = personality.BudgetWeights;
        }

        _unitsByPersonality = unitsDic.ToFrozenDictionary();
        _budgetByPersonality = weightsDic.ToFrozenDictionary();
    }

    public void StartRecruitment(
        Faction faction,
        AiPersonalityType personalityType,
        IReadOnlyCollection<Army> armies,
        IReadOnlyCollection<ProductionOption<UnitType>> availableUnits
    )
    {
        var orderedUnits = _unitsByPersonality[personalityType];
        var availableGold = (int)(faction.Gold * _budgetByPersonality[personalityType].Recruitment);

        foreach (var unit in orderedUnits)
        {
            if (availableGold < unit.Cost) continue;

            var availableUnit = availableUnits.FirstOrDefault(u => u.Type == unit.Type);

            if (availableUnit != default)
            {
                foreach (var army in armies)
                {
                    while (availableGold >= availableUnit.Cost)
                    {
                        if (army.RecruitUnit(_unitCatalog.GetTemplate(availableUnit.Type)).IsSuccess)
                        {
                            faction.SpendGold(availableUnit.Cost);
                            availableGold -= availableUnit.Cost;
                        }
                        else break;
                    }
                }
            }
        }
    }

    private static ProductionOption<UnitType> EvaluateUnitUtility(UnitTemplate unit, AiPersonality personality)
    {
        float multiplier = unit.Category switch
        {
            UnitCategory.Infantry => personality.UnitWeights.InfantryMultiplier,
            UnitCategory.RangeInfantry => personality.UnitWeights.RangeInfantryMultiplier,
            _ => throw new SwitchExpressionException($"Unhandled unit category {unit.Category}")
        };

        var utility = (int)(unit.AiUtility * multiplier);

        return new ProductionOption<UnitType>(
            unit.DisplayName, unit.Type, unit.Cost, unit.TurnsToRecruit, unit.ProductionCategory, utility);
    }
}