using Auth.Application.Abstractions;
using Auth.Application.Dtos;
using Auth.Domain.Entities;
using Auth.Infrastructure.Auth.Abstractions;
using Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SharedLibrary.Domain.Enums;

namespace Auth.Application.Handlers.Commands.Auth.Registration;

public sealed class RegistrationCommandHandler(
	IApplicationDbContext dbContext,
	IJwtService jwtService,
	IPasswordHashService passwordHashService,
	IValidator<RegistrationCommand> validator)
	: IRequestHandler<RegistrationCommand, TokensDto>
{
	public async Task<TokensDto> Handle(RegistrationCommand request, CancellationToken ct = default)
	{
		var validation = await validator.ValidateAsync(request, ct);
		if (!validation.IsValid)
			throw new ValidationException(validation.Errors);

		var existUser = await dbContext.Users
			.AsNoTracking()
			.Where(u => u.Email == request.Email)
			.FirstOrDefaultAsync(ct);

		if (existUser is not null)
			throw new AlreadyExistsException($"User with this email already exists.");

		const Role role = Role.User;

		var user = new User(
			request.Email,
			passwordHashService.Generate(request.Password),
			role,
			request.FirstName,
			request.LastName);

		var accessTokenString = jwtService.GenerateAccessToken(user.Id, role);
		var refreshTokenString = jwtService.GenerateRefreshToken();

		var refreshToken = new RefreshToken(
			user.Id,
			refreshTokenString,
			jwtService.GetRefreshTokenExpirationDays());

		await dbContext.Users.AddAsync(user, ct);
		await dbContext.RefreshTokens.AddAsync(refreshToken, ct);
		await dbContext.SaveChangesAsync(ct);

		return new TokensDto(accessTokenString, refreshTokenString);
	}
}
