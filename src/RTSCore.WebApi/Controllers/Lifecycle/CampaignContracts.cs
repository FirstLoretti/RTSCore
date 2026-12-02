using RTSCore.Domain;

namespace RTSCore.WebApi.Controllers.Lifecycle;

public sealed record StartCampaignRequest(IReadOnlyCollection<FactionType> PlayersFactions);

public sealed record EndTurnRequest(FactionType Faction);