using Auth.API.Contracts;
using Auth.Application.Dtos;
using Auth.Application.Handlers.Commands.Auth.ChangePassword;
using Auth.Application.Handlers.Commands.Auth.Registration;
using Auth.Application.Handlers.Commands.Auth.Unauthorize;
using Auth.Application.Handlers.Commands.Tokens.GenerateTokens;
using Auth.Application.Handlers.Queries.Auth.Login;
using Auth.Application.Handlers.Queries.Tokens.GetByRefreshToken;
using Auth.Application.Handlers.Queries.Users.GetUserById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SharedLibrary.Domain.Contracts;
using SharedLibrary.Domain.Enums;
using SharedLibrary.Utilities.Abstractions;

namespace Auth.API.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(IMediator mediator, ICookieService cookieService) : ControllerBase
{
	[HttpGet("refresh-token")]
	public async Task<IActionResult> RefreshToken(CancellationToken ct = default)
	{
		var refreshToken = cookieService.GetRefreshToken();

		var userRoleDto = await mediator.Send(new GetByRefreshTokenQuery(refreshToken), ct);
		var authResultDto = await mediator.Send(new GenerateTokensCommand(userRoleDto.Id, userRoleDto.Role), ct);

		cookieService.AppendRefreshToken(authResultDto.RefreshToken);

		var tokens = new TokensDto(authResultDto.AccessToken, authResultDto.RefreshToken);
		return Ok(new ApiResponse<TokensDto>(tokens));
	}

	[HttpGet("authorize")]
	[Authorize(Policy = nameof(Role.All))]
	public async Task<IActionResult> Authorize(CancellationToken ct = default)
	{
		var (userId, _) = cookieService.GetUserFromClaims(User);

		var user = await mediator.Send(new GetUserByIdQuery(userId), ct);

		return Ok(new ApiResponse<UserDto>(user));
	}

	[HttpGet("unauthorize")]
	[Authorize(Policy = nameof(Role.All))]
	public async Task<IActionResult> Unauthorize(CancellationToken ct = default)
	{
		var (userId, _) = cookieService.GetUserFromClaims(User);

		cookieService.DeleteRefreshToken();

		await mediator.Send(new UnauthorizeCommand(userId), ct);

		return Ok(new ApiResponse<string>("Unauthorize success."));
	}

	[HttpPost("login")]
	public async Task<IActionResult> Login([FromBody] LoginQuery request, CancellationToken ct = default)
	{
		var existUser = await mediator.Send(request, ct);
		var authResultDto = await mediator.Send(new GenerateTokensCommand(existUser.Id, existUser.Role), ct);

		cookieService.AppendRefreshToken(authResultDto.RefreshToken);

		var tokens = new TokensDto(authResultDto.AccessToken, authResultDto.RefreshToken);
		return Ok(new ApiResponse<TokensDto>(tokens));
	}

	[HttpPost("registration")]
	public async Task<IActionResult> Registration([FromBody] RegistrationCommand request, CancellationToken ct = default)
	{
		var authResultDto = await mediator.Send(request, ct);

		var tokens = new TokensDto(authResultDto.AccessToken, authResultDto.RefreshToken);
		return Ok(new ApiResponse<TokensDto>(tokens));
	}

	[HttpPost("change-password")]
	public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken ct = default)
	{
		var (userId, _) = cookieService.GetUserFromClaims(User);

		await mediator.Send(new ChangePasswordCommand(userId, request.OldPassword, request.NewPassword), ct);

		return Ok();
	}
}
