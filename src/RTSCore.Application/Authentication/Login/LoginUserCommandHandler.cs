using MediatR;

using RTSCore.Application.Common;
using RTSCore.Application.Repositories;
using RTSCore.Domain.Common;
using RTSCore.Domain.Entities.Users;
using RTSCore.Domain.Errors;

namespace RTSCore.Application.Authentication.Login;

public sealed class LoginUserCommandHandler(
    IUnitOfWork unitOfWork,
    IJwtTokenProvider jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IPasswordHasher passwordHasher
) : IRequestHandler<LoginUserCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(LoginUserCommand request, CancellationToken ct)
    {
        var user = await unitOfWork.UserRepository.GetAsync(request.Name, ct);
        if (user == null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            return AuthErrors.InvalidCredentials;

        var refreshToken = refreshTokenGenerator.Generate();
        var accessToken = jwtTokenGenerator.GenerateToken(user);

        var refreshTokenEntity = new RefreshToken(user.Id, refreshToken, DateTime.UtcNow.AddDays(30));

        await unitOfWork.RefreshTokenRepository.RemoveTokensAsync(user.Id, ct);

        unitOfWork.RefreshTokenRepository.Add(refreshTokenEntity);
        await unitOfWork.SaveChangesAsync(ct);

        return new AuthResponse(accessToken, refreshToken);
    }
}