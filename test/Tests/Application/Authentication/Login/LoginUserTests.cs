using FluentAssertions;

using Microsoft.AspNetCore.Identity;

using NSubstitute;

using RTSCore.Application;
using RTSCore.Application.Authentication;
using RTSCore.Application.Authentication.Login;
using RTSCore.Application.Common;
using RTSCore.Application.Repositories;
using RTSCore.Domain.Entities.Users;
using RTSCore.Domain.Errors;

namespace Tests.Application.Authentication.Login;

public sealed class LoginUserTests
{
    private readonly IJwtTokenProvider _jwtTokenGenerator = Substitute.For<IJwtTokenProvider>();
    private readonly IRefreshTokenGenerator _refreshTokenGenerator = Substitute.For<IRefreshTokenGenerator>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();

    private LoginUserCommandHandler CreateHandler() => new(
        _unitOfWork,
        _jwtTokenGenerator,
        _refreshTokenGenerator,
        _passwordHasher
    );

    [Fact]
    public async Task Handle_ShouldReturnFailureAndNotSaveChanges_WhenUserNotExist()
    {
        var command = new LoginUserCommand("testName", "testPass");

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidCredentials);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }

    [Fact]
    public async Task Handle_ShouldReturnFailureAndNotSaveChanges_WhenWrongPass()
    {
        var user = new User("testName", "testHash");
        var command = new LoginUserCommand(user.Name, "wrongPass");

        _unitOfWork.UserRepository.GetAsync(user.Name, default).ReturnsForAnyArgs(user);
        _passwordHasher.Verify(command.Password, user.PasswordHash).Returns(false);

        var result = await CreateHandler().Handle(command, CancellationToken.None);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthErrors.InvalidCredentials);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync(default);
    }
}