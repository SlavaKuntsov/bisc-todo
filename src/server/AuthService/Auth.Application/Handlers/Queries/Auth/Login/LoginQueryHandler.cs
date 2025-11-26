using Auth.Application.Abstractions;
using Auth.Application.Dtos;
using Auth.Infrastructure.Auth.Abstractions;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Auth.Application.Handlers.Queries.Auth.Login;

public sealed class LoginQueryHandler(IApplicationDbContext dbContext, IPasswordHashService passwordHashService)
	: IRequestHandler<LoginQuery, UserRoleDto>
{
	public async Task<UserRoleDto> Handle(LoginQuery request, CancellationToken ct = default)
	{
		var existUser = await dbContext.Users
			.AsNoTracking()
			.Where(u => u.Email == request.Email)
			.FirstOrDefaultAsync(ct)
			?? throw new NotFoundException($"User with email {request.Email} doesn't exist.");

		var isCorrect = passwordHashService.Verify(request.Password, existUser.PasswordHash);

		if (!isCorrect)
			throw new UnauthorizedAccessException("Incorrect password.");

		return new UserRoleDto(existUser.Id, existUser.Role);
	}
}