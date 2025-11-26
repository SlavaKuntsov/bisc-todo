using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Abstractions;

namespace Todo.Application.Handlers.Commands.Items.DeleteItem;

public sealed class DeleteItemCommandHandler(IApplicationDbContext dbContext)
	: IRequestHandler<DeleteItemCommand>
{
	public async Task Handle(DeleteItemCommand request, CancellationToken ct = default)
	{
		var existItem = await dbContext.Items
			.Where(x => x.UserId == request.UserId && x.Id == request.Id)
			.FirstOrDefaultAsync(ct)
			?? throw new NotFoundException($"Todo item with id {request.Id} doesn't exist.");

		dbContext.Items.Remove(existItem);
		await dbContext.SaveChangesAsync(ct);

		return;
	}
}
