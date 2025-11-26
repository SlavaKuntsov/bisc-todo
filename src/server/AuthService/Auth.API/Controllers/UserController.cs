using Auth.API.Contracts;
using Auth.Application.Dtos;
using Auth.Application.Handlers.Commands.Users.UpdateUser;
using Auth.Application.Handlers.Queries.Users.GetUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedLibrary.Domain.Contracts;
using SharedLibrary.Domain.Enums;
using SharedLibrary.Utilities.Abstractions;

namespace Auth.API.Controllers;

[ApiController]
[Route("user")]
public class UserController(IMediator mediator) : ControllerBase
{
	[HttpGet]
	[Authorize(Policy = nameof(Role.Admin))]
	public async Task<IActionResult> Get(CancellationToken ct = default)
	{
		var users = await mediator.Send(new GetUsersQuery(), ct);
		return Ok(new ApiResponse<IList<UserDto>>(users));
	}

	[HttpPatch]
	[Authorize(Policy = nameof(Role.All))]
	public async Task<IActionResult> Upate(
		[FromServices] ICookieService cookieService,
		[FromBody] UpdateUserRequest request,
		CancellationToken ct = default)
	{
		var (userId, _) = cookieService.GetUserFromClaims(User);

		var user = await mediator.Send(new UpdateUserCommand(
			userId,
			request.FirstName,
			request.LastName), ct);

		return Ok(new ApiResponse<UserDto>(user));
	}

	[HttpDelete]
	[Authorize(Policy = nameof(Role.All))]
	public async Task<IActionResult> Delete(
		[FromServices] ICookieService cookieService,
		CancellationToken ct = default)
	{
		var (userId, _) = cookieService.GetUserFromClaims(User);

		await mediator.Send(new DeleteUserCommand(userId), ct);

		return NoContent();
	}
}
