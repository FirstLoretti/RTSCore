using FluentValidation;

namespace RTSCore.Application.Campaign.UnitRecruitment.RecruitmentOptions;

public sealed class GetRecruitmentOptionsQueryValidator : AbstractValidator<GetRecruitmentOptionsQuery>
{
    public GetRecruitmentOptionsQueryValidator()
    {
        RuleFor(q => q.CityId).NotEmpty();
    }
}