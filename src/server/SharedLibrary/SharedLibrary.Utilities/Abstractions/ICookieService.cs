using System.Security.Claims;
using SharedLibrary.Domain.Enums;

namespace SharedLibrary.Utilities.Abstractions;

public interface ICookieService
{
	void AppendRefreshToken(string refreshToken);
	public void DeleteRefreshToken();
	public string GetRefreshToken();
	(Guid, Role) GetUserFromClaims(ClaimsPrincipal user);
}