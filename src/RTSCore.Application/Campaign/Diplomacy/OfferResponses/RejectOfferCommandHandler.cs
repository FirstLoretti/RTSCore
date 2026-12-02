using Ardalis.GuardClauses;

using MediatR;

using RTSCore.Application.Repositories;
using RTSCore.Domain.Common;

namespace RTSCore.Application.Campaign.Diplomacy.OfferResponses;

public sealed class RejectOfferCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<RejectOfferCommand, Result>
{
    public async Task<Result> Handle(RejectOfferCommand request, CancellationToken ct)
    {
        var offer = await unitOfWork.DiplomacyOfferRepository.GetAsync(request.OfferId, ct);
        Guard.Against.NotFound(request.OfferId, offer);

        var result = offer.Reject();
        if (result.IsFailure) return result;

        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}