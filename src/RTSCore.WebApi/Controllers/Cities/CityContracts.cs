using RTSCore.Domain.Entities.Cities;

namespace RTSCore.WebApi.Controllers.Cities;

public sealed record ConstructBuildingRequest(BuildingType BuildingType);