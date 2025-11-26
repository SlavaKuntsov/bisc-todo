using Auth.Application.Dtos;
using MediatR;

namespace Auth.Application.Handlers.Commands.Users.UpdateUser;

public sealed record UpdateUserCommand(Guid UserId, string FirstName, string LastName) : IRequest<UserDto>;
