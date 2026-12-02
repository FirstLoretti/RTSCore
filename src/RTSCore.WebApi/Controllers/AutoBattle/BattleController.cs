using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RTSCore.Application.Campaign.AutoBattle;
using RTSCore.Domain.Entities.Armies.Combat;

namespace RTSCore.WebApi.Controllers.AutoBattle;

[Authorize]
[ApiController]
[Route("api/battle")]
public class BattleController(IMediator mediator) : ControllerBase
{
    [HttpPost("calculate")]
    public async Task<ActionResult<BattleResult>> Calculate(StartAutoBattleRequest request, CancellationToken ct)
    {
        var command = new AutoBattleCommand(new(request.AttackerId), new(request.DefenderId));
        var result = await mediator.Send(command, ct);

        return Ok(result);
    }
}