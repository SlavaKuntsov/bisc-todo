using Auth.Application.Abstractions;
using Auth.Application.Dtos;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SharedLibrary.Common.Enums;

namespace Auth.Application.Handlers.Commands.Users.UpdateUser;

public sealed class UpdateUserCommandHandler(IApplicationDbContext dbContext)
	: IRequestHandler<UpdateUserCommand, UserDto>
{
	public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken ct = default)
	{
		var existUser = await dbContext.Users
			.Where(u => u.Id == request.UserId)
			.FirstOrDefaultAsync(ct)
			?? throw new NotFoundException($"User with id {request.UserId} doesn't exist.");

		existUser.FirstName = request.FirstName;
		existUser.LastName = request.LastName;

		await dbContext.SaveChangesAsync(ct);

		return new UserDto(
			existUser.Id,
			existUser.Email,
			existUser.Role.GetDescription(),
			existUser.FirstName,
			existUser.LastName);
	}
}
