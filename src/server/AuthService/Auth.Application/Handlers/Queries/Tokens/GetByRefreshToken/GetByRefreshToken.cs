using Auth.Application.Abstractions;
using Auth.Application.Dtos;
using Auth.Infrastructure.Auth.Abstractions;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Auth.Application.Handlers.Queries.Tokens.GetByRefreshToken;

public sealed class GetByRefreshTokenQueryHandler(IApplicationDbContext dbContext, IJwtService jwtService)
	: IRequestHandler<GetByRefreshTokenQuery, UserRoleDto>
{
	public async Task<UserRoleDto> Handle(GetByRefreshTokenQuery request, CancellationToken ct = default)
	{
		var existRefreshToken = await dbContext.RefreshTokens
			.AsNoTracking()
			.Where(i => i.Token == request.RefreshToken)
			.FirstOrDefaultAsync(ct);

		var userId = jwtService.ValidaRefreshTokenAsync(existRefreshToken);

		if (userId == Guid.Empty)
			throw new InvalidTokenException("Invalid refresh token.");

		var user = await dbContext.Users
			 .AsNoTracking()
			 .Where(u => u.Id == userId)
			 .FirstOrDefaultAsync(ct)
			 ?? throw new NotFoundException("User not found.");

		return new UserRoleDto(userId, user.Role);
	}
}