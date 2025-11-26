using MediatR;

namespace Auth.Application.Handlers.Commands.Auth.Unauthorize;

public sealed record UnauthorizeCommand(Guid Id) : IRequest;
