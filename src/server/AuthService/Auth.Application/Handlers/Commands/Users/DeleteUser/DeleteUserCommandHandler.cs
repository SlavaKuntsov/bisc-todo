using Auth.Application.Abstractions;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Auth.Application.Handlers.Commands.Users.UpdateUser;

public sealed class DeleteUserCommandHandler(IApplicationDbContext dbContext)
	: IRequestHandler<DeleteUserCommand>
{
	public async Task Handle(DeleteUserCommand request, CancellationToken ct = default)
	{
		var existUser = await dbContext.Users
			.Where(u => u.Id == request.Id)
			.FirstOrDefaultAsync(ct)
			?? throw new NotFoundException($"User with id {request.Id} doesn't exist.");

		// типа должны удалять и все его todo items но я аля не имею доступа к другому микросервису 

		dbContext.Users.Remove(existUser);
		await dbContext.SaveChangesAsync(ct);
	}
}