using MediatR;

using RTSCore.Domain.Entities.Users;

namespace RTSCore.Application.Authentication.Logout;

public sealed record LogoutUserCommand(UserId UserId) : IRequest;