using Ardalis.GuardClauses;

using FluentAssertions;

using NSubstitute;

using RTSCore.Application.Campaign.UnitRecruitment.RecruitmentOptions;
using RTSCore.Application.Repositories;

namespace Tests.Application.Campaign.UnitRecruitment;

public sealed class GetRecruitOptionsTests
{
    [Fact]
    public async Task Handle_ShouldThrow_WhenCityNotFound()
    {
        var repository = Substitute.For<ICityRepository>();
        var handler = new GetRecruitmentOptionsQueryHandler(repository, TestData.UnitCatalog);

        var action = () => handler.Handle(new GetRecruitmentOptionsQuery(default), default);

        await action.Should().ThrowAsync<NotFoundException>();
    }
}