using RTSCore.Domain.Common;
using RTSCore.Domain.Entities.Users;

namespace RTSCore.Application.Authentication;

public interface IJwtTokenProvider
{
    string Generate(User user);

    Result<UserId> ValidateExpiredToken(string token);
}