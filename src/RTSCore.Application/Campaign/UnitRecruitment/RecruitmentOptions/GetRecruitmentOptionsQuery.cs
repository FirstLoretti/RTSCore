using System.Collections.Immutable;

using MediatR;

using RTSCore.Domain.Entities.Armies;
using RTSCore.Domain.Entities.Cities;

namespace RTSCore.Application.Campaign.UnitRecruitment.RecruitmentOptions;

public sealed record GetRecruitmentOptionsQuery(
    CityId CityId
) : IRequest<ImmutableArray<ProductionOption<UnitType>>>;