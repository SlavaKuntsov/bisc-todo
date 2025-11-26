using Auth.Application.Dtos;
using MediatR;
using SharedLibrary.Domain.Enums;

namespace Auth.Application.Handlers.Commands.Tokens.GenerateTokens;

public sealed record GenerateTokensCommand(Guid UserId, Role Role) : IRequest<TokensDto>;
