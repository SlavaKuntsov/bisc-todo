using Auth.Domain.Entities;
using SharedLibrary.Domain.Enums;

namespace Auth.Infrastructure.Auth.Abstractions;

public interface IJwtService
{
	public string GenerateAccessToken(Guid id, Role role);
	public string GenerateRefreshToken();
	public Guid ValidaRefreshTokenAsync(RefreshToken? existRefreshToken);
	public int GetRefreshTokenExpirationDays();
}