using RTSCore.Domain;

namespace RTSCore.WebApi.Controllers.Diplomacy;

public sealed record SendOfferRequest(FactionType Initiator, FactionType Target);