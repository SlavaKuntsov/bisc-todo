using MediatR;

namespace Auth.Application.Handlers.Commands.Users.UpdateUser;

public sealed record DeleteUserCommand(Guid Id) : IRequest;
