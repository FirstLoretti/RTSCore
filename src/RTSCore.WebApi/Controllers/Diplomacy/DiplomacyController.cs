using MediatR;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using RTSCore.Application.Campaign.Diplomacy.GetInboxOffers;
using RTSCore.Application.Campaign.Diplomacy.OfferResponses;
using RTSCore.Application.Campaign.Diplomacy.PeaceNegotiation;
using RTSCore.Application.Campaign.Diplomacy.TradeProposal;
using RTSCore.Application.Campaign.Diplomacy.WarDeclaration;
using RTSCore.Domain;
using RTSCore.Domain.Entities.Campaigns;
using RTSCore.Domain.Entities.Diplomacy;
using RTSCore.WebApi.Common;

namespace RTSCore.WebApi.Controllers.Diplomacy;

[Authorize]
[ApiController]
[Route("api/diplomacy")]
public sealed class DiplomacyController(IMediator mediator) : ControllerBase
{
    [HttpGet("{campaignId:guid}/inbox")]
    public async Task<IActionResult> GetInboxOffers(Guid campaignId, [FromQuery] FactionType faction, CancellationToken ct)
    {
        var command = new GetInboxOffersQuery(new CampaignId(campaignId), faction);
        var offers = await mediator.Send(command, ct);

        return Ok(offers);
    }

    [HttpPatch("offers/{offerId:guid}/accept")]
    public async Task<IActionResult> AcceptOffer(Guid offerId, CancellationToken ct)
    {
        var command = new AcceptOfferCommand(new DiplomacyOfferId(offerId));
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPatch("offers/{offerId:guid}/reject")]
    public async Task<IActionResult> RejectOffer(Guid offerId, CancellationToken ct)
    {
        var command = new RejectOfferCommand(new DiplomacyOfferId(offerId));
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPost("{campaignId:guid}/offers/peace")]
    public async Task<IActionResult> SendPeaceOffer(Guid campaignId, SendOfferRequest request, CancellationToken ct)
    {
        var command = new SendPeaceOfferCommand(new CampaignId(campaignId), request.Initiator, request.Target);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPost("{campaignId:guid}/offers/trade")]
    public async Task<IActionResult> SendTradeOffer(Guid campaignId, SendOfferRequest request, CancellationToken ct)
    {
        var command = new SendTradeOfferCommand(new CampaignId(campaignId), request.Initiator, request.Target);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }

    [HttpPatch("{campaignId:guid}/war")]
    public async Task<IActionResult> DeclareWar(Guid campaignId, SendOfferRequest request, CancellationToken ct)
    {
        var command = new DeclareWarCommand(new CampaignId(campaignId), request.Initiator, request.Target);
        var result = await mediator.Send(command, ct);

        return result.ToActionResult(HttpContext);
    }
}