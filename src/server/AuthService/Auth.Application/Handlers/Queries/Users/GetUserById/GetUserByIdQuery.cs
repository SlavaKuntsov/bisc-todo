using Auth.Application.Dtos;
using MediatR;

namespace Auth.Application.Handlers.Queries.Users.GetUserById;

public sealed record GetUserByIdQuery(Guid Id) : IRequest<UserDto>;
