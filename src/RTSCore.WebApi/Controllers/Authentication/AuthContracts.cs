namespace RTSCore.WebApi.Controllers.Authentication;

public sealed record RegisterUserRequest(string Name, string Password);

public sealed record LoginUserRequest(string Name, string Password);

public sealed record RefreshTokensRequest(string AccessToken, string RefreshToken);