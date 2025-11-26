using Auth.Application.Dtos;
using MediatR;

namespace Auth.Application.Handlers.Queries.Tokens.GetByRefreshToken;

public sealed record GetByRefreshTokenQuery(string RefreshToken) : IRequest<UserRoleDto>;
