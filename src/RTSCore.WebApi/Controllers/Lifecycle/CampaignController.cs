using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RTSCore.Application.Campaign.Lifecycle;
using RTSCore.Domain.Entities.Campaigns;
using RTSCore.WebApi.Common;

namespace RTSCore.WebApi.Controllers.Lifecycle;

[Authorize]
[ApiController]
[Route("api/campaign")]
public class CampaignController(IMediator mediator) : ControllerBase
{
    [HttpPost("start")]
    public async Task<IActionResult> Start(StartCampaignRequest request, CancellationToken ct)
    {
        var command = new StartCampaignCommand([.. request.PlayersFactions]);
        var campaigId = await mediator.Send(command, ct);

        return Ok(campaigId.Value);
    }

    [HttpPost("{campaignId:guid}/end-turn")]
    public async Task<IActionResult> EndTurn(Guid campaignId, EndTurnRequest request, CancellationToken ct)
    {
        var command = new EndTurnCommand(new CampaignId(campaignId), request.Faction);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }
}