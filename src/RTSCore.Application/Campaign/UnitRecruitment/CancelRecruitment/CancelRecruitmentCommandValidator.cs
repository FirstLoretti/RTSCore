using FluentValidation;

namespace RTSCore.Application.Campaign.UnitRecruitment.CancelRecruitment;

public sealed class CancelRecruitmentCommandValidator : AbstractValidator<CancelRecruitmentCommand>
{
    public CancelRecruitmentCommandValidator()
    {
        RuleFor(c => c.UnitId).NotEmpty();
        RuleFor(c => c.ArmyId).NotEmpty();
    }
}