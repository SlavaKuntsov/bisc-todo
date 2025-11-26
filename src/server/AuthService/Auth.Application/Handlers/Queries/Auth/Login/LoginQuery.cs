using Auth.Application.Dtos;
using MediatR;

namespace Auth.Application.Handlers.Queries.Auth.Login;

public sealed record LoginQuery(string Email, string Password) : IRequest<UserRoleDto>;
