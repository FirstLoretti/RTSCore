namespace RTSCore.Domain.Errors;

public static class AuthErrors
{
    public static Error InvalidCredentials { get; } = new(
        "Auth.InvalidCredentials",
        "Invalid username or password.",
        ErrorType.Unauthorized
    );

    public static Error Unauthorized(string message) => new(
        "Auth.Unauthorized",
        message,
        ErrorType.Unauthorized
    );

    public static Error RefreshTokenCompromized { get; } = new(
        "Auth.RefreshTokenCompromized",
        "Refresh token is compromized. Please log in again.",
        ErrorType.Unauthorized
    );

    public static Error UserAlreadyExist(string name) => new(
        "Auth.UserAlreadyExist",
        $"User with name: {name} already exist.",
        ErrorType.Conflict
    );
}