using Ardalis.GuardClauses;

using MediatR;

using RTSCore.Application.Repositories;
using RTSCore.Domain.Common;

namespace RTSCore.Application.Campaign.CityConstruction.CancelConstruction;

public sealed class CancelConstructBuildingCommandHandler(
    IUnitOfWork unitOfWork
) : IRequestHandler<CancelConstructBuildingCommand, Result>
{
    public async Task<Result> Handle(CancelConstructBuildingCommand request, CancellationToken ct)
    {
        var city = await unitOfWork.CityRepository.GetAsync(request.CityId, ct);
        Guard.Against.NotFound(request.CityId, city);

        var result = city.CancelConstruction(request.BuildingId);
        if (result.IsFailure) return result.Error;

        await unitOfWork.SaveChangesAsync(ct);
        return result;
    }
}