using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SharedLibrary.Common.Enums;
using SharedLibrary.Domain.Constants;
using SharedLibrary.Domain.Enums;
using SharedLibrary.Utilities.Abstractions;

namespace SharedLibrary.Utilities.Services
{
	public class CookieService(IHttpContextAccessor httpContextAccessor) : ICookieService
	{
		public void AppendRefreshToken(string refreshToken)
		{
			var httpContext = httpContextAccessor.HttpContext
				?? throw new InvalidOperationException("No active HTTP context available.");

			httpContext.Response.Cookies.Append(JwtConstants.RefreshCookieName, refreshToken);
		}

		public void DeleteRefreshToken()
		{
			var httpContext = httpContextAccessor.HttpContext
				?? throw new InvalidOperationException("No active HTTP context available.");

			httpContext.Response.Cookies.Delete(JwtConstants.RefreshCookieName);
		}

		public string GetRefreshToken()
		{
			var httpContext = httpContextAccessor.HttpContext
				?? throw new InvalidOperationException("No active HTTP context available.");

			if (httpContext.Request.Cookies.TryGetValue(JwtConstants.RefreshCookieName, out var refreshToken))
				return refreshToken;

			if (string.IsNullOrWhiteSpace(refreshToken))
				throw new InvalidOperationException("Refresh token is null or empty.");

			throw new InvalidOperationException("Refresh token out not found in cookies.");
		}

		public (Guid, Role) GetUserFromClaims(ClaimsPrincipal user)
		{
			var claimUserId = user.FindFirst(ClaimTypes.NameIdentifier)
				 ?? throw new UnauthorizedAccessException("User ID not found in claims.");

			if (!Guid.TryParse(claimUserId.Value, out var userId))
				throw new UnauthorizedAccessException("Invalid User ID format in claims.");

			var claimUserRole = user.FindFirst(ClaimTypes.Role);
			Role userRole;

			if (user.IsInRole(Role.Admin.GetDescription()))
				userRole = Role.Admin;
			else if (user.IsInRole(Role.User.GetDescription()))
				userRole = Role.User;
			else if (user.IsInRole(Role.All.GetDescription()))
				userRole = Role.All;
			else
				throw new UnauthorizedAccessException("Invalid User Role in claims.");

			return (userId, userRole);
		}
	}
}