using Auth.Application.Abstractions;
using Auth.Application.Dtos;
using Auth.Domain.Entities;
using Auth.Infrastructure.Auth.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Auth.Application.Handlers.Commands.Tokens.GenerateTokens;

public sealed class GenerateTokensCommandHandler(IApplicationDbContext dbContext, IJwtService jwtService)
	: IRequestHandler<GenerateTokensCommand, TokensDto>
{
	public async Task<TokensDto> Handle(GenerateTokensCommand request, CancellationToken ct = default)
	{
		var accessTokenString = jwtService.GenerateAccessToken(request.UserId, request.Role);
		var newRefreshTokenString = jwtService.GenerateRefreshToken();

		var newRefreshToken = new RefreshToken(
			request.UserId,
			newRefreshTokenString,
			jwtService.GetRefreshTokenExpirationDays());

		var existRefreshToken = await dbContext.RefreshTokens
			.AsNoTracking()
			.Where(t => t.UserId == request.UserId)
			.FirstOrDefaultAsync(ct);

		if (existRefreshToken is not null)
		{
			await dbContext.RefreshTokens
				.Where(t => t.Id == existRefreshToken.Id)
				.ExecuteUpdateAsync(s => s
					.SetProperty(t => t.Token, newRefreshToken.Token)
					.SetProperty(t => t.ExpiresAt, newRefreshToken.ExpiresAt),
					ct);
		}
		else
		{
			await dbContext.RefreshTokens.AddAsync(newRefreshToken, ct);
		}

		await dbContext.SaveChangesAsync(ct);

		return new TokensDto(accessTokenString, newRefreshTokenString);
	}
}