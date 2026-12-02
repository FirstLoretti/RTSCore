using MediatR;

using RTSCore.Domain.Common;
using RTSCore.Domain.Entities.Armies;

namespace RTSCore.Application.Campaign.UnitRecruitment.CancelRecruitment;

public sealed record CancelRecruitmentCommand(ArmyId ArmyId, UnitId UnitId) : IRequest<Result>;