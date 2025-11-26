using Auth.Application.Dtos;
using MediatR;

namespace Auth.Application.Handlers.Queries.Users.GetUsers;

public sealed record GetUsersQuery : IRequest<IList<UserDto>>;
