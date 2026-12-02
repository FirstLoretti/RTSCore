using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RTSCore.Application.Campaign.ArmyCreation;
using RTSCore.Application.Campaign.ArmyMovement;
using RTSCore.Application.Campaign.DisbandUnit;
using RTSCore.Application.Campaign.UnitRecruitment.CancelRecruitment;
using RTSCore.Application.Campaign.UnitRecruitment.StartRecruitment;
using RTSCore.Domain.Entities.Armies;
using RTSCore.Domain.Entities.Cities;
using RTSCore.WebApi.Common;

namespace RTSCore.WebApi.Controllers.Armies;

[Authorize]
[ApiController]
[Route("api/army")]
public sealed class ArmyController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateArmy(CreateArmyRequest request, CancellationToken ct)
    {
        var command = new CreateArmyCommand(new CityId(request.CityId), request.GeneralType);
        var result = await mediator.Send(command, ct);

        return Ok(result.Value);
    }

    [HttpPost("{armyId:guid}/units")]
    public async Task<IActionResult> RecruitUnit(Guid armyId, RecruitUnitRequest request, CancellationToken ct)
    {
        var command = new RecruitUnitCommand(new ArmyId(armyId), new CityId(request.CityId), request.UnitType);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPatch("{armyId:guid}/position")]
    public async Task<IActionResult> Move(Guid armyId, MoveArmyRequest request, CancellationToken ct)
    {
        var command = new MoveArmyCommand(new ArmyId(armyId), request.X, request.Y);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpDelete("{armyId:guid}/units/{unitId:guid}")]
    public async Task<IActionResult> DisbandUnit(Guid armyId, Guid unitId, CancellationToken ct)
    {
        var command = new DisbandUnitCommand(new ArmyId(armyId), new UnitId(unitId));
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpDelete("{armyId:guid}/units/{unitId:guid}/recruitment")]
    public async Task<IActionResult> CancelRecruitment(Guid armyId, Guid unitId, CancellationToken ct)
    {
        var command = new CancelRecruitmentCommand(new ArmyId(armyId), new UnitId(unitId));
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }
}