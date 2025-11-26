using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Auth.Domain.Entities;
using Auth.Infrastructure.Auth.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SharedLibrary.Common.Enums;
using SharedLibrary.Common.Options;
using SharedLibrary.Domain.Enums;

namespace Auth.Infrastructure.Auth.Services;

public class JwtService(IOptions<JwtOptions> jwtOptions) : IJwtService
{
	private readonly JwtOptions _jwtOptions = jwtOptions.Value;

	public string GenerateAccessToken(Guid id, Role role)
	{
		Claim[] claims = [
			new(ClaimTypes.NameIdentifier, id.ToString()),
			new(ClaimTypes.Role, role.GetDescription())
			];

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));
		var cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		var token = new JwtSecurityToken(
			claims: claims,
			expires: DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenExpirationMinutes),
			signingCredentials: cred);

		return new JwtSecurityTokenHandler().WriteToken(token);
	}

	public string GenerateRefreshToken()
	{
		var randomBytes = new byte[64];
		using var rng = RandomNumberGenerator.Create();
		rng.GetBytes(randomBytes);
		return Convert.ToBase64String(randomBytes);
	}

	public int GetRefreshTokenExpirationDays()
	{
		return _jwtOptions.RefreshTokenExpirationDays;
	}

	public Guid ValidaRefreshTokenAsync(RefreshToken? existRefreshToken)
	{
		if (existRefreshToken?.UserId == null || existRefreshToken.IsRevoked || existRefreshToken.ExpiresAt < DateTime.UtcNow)
		{
			return Guid.Empty;
		}
		return existRefreshToken.UserId;
	}
}