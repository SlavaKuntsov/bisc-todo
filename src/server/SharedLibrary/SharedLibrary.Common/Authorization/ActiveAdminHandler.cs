using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SharedLibrary.Common.Enums;
using SharedLibrary.Domain.Enums;

namespace SharedLibrary.Common.Authorization;

public class ActiveAdminHandler : AuthorizationHandler<ActiveAdminRequirment>
{
	protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, ActiveAdminRequirment requirement)
	{
		var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
		var userRole = context.User.FindFirst(ClaimTypes.Role);

		if (userIdClaim == null || userRole == null)
		{
			context.Fail();
			return Task.CompletedTask;
		}

		if (!context.User.IsInRole(Role.Admin.GetDescription()) && !context.User.IsInRole(Role.User.GetDescription()))
		{
			context.Fail();
			return Task.CompletedTask;
		}

		context.Succeed(requirement);
		return Task.CompletedTask;
	}
}
