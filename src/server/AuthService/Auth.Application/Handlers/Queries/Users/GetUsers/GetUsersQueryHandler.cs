using Auth.Application.Abstractions;
using Auth.Application.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SharedLibrary.Common.Enums;

namespace Auth.Application.Handlers.Queries.Users.GetUsers;

public sealed class GetUsersQueryHandler(IApplicationDbContext dbContext)
	: IRequestHandler<GetUsersQuery, IList<UserDto>>
{
	public async Task<IList<UserDto>> Handle(GetUsersQuery request, CancellationToken ct = default)
	{
		return await dbContext.Users
			.AsNoTracking()
			.Select(u => new UserDto(
					u.Id,
					u.Email,
					u.Role.GetDescription(),
					u.FirstName,
					u.LastName
				))
			.ToListAsync(ct);
	}
}
