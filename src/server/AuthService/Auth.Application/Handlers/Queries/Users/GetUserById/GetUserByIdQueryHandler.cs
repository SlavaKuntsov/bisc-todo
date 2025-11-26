using Auth.Application.Abstractions;
using Auth.Application.Dtos;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SharedLibrary.Common.Enums;

namespace Auth.Application.Handlers.Queries.Users.GetUserById;

public sealed class GetUserByIdQueryHandler(IApplicationDbContext dbContext)
	: IRequestHandler<GetUserByIdQuery, UserDto>
{
	public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken ct = default)
	{
		var user = await dbContext.Users
			.AsNoTracking()
			.Where(i => i.Id == request.Id)
			.FirstOrDefaultAsync(ct)
			?? throw new NotFoundException($"User with id {request.Id} doesn't exist.");

		return new UserDto(
			user.Id,
			user.Email,
			user.Role.GetDescription(),
			user.FirstName,
			user.LastName);
	}
}