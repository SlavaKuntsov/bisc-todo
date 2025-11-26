using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Abstractions;
using Todo.Domain.Entities;

namespace Todo.Application.Handlers.Commands.Items.UpdateItem;

public sealed class UpdateItemCommandHandler(IApplicationDbContext dbContext)
	: IRequestHandler<UpdateItemCommand, Item>
{
	public async Task<Item> Handle(UpdateItemCommand request, CancellationToken ct = default)
	{
		var existItem = await dbContext.Items
			.Where(x => x.UserId == request.UserId && x.Id == request.Id)
			.FirstOrDefaultAsync(ct)
			?? throw new NotFoundException($"Todo item with id {request.Id} doesn't exist.");

		existItem.Title = request.Title;
		existItem.Description = request.Descriptin;
		existItem.Status = request.Status;
		existItem.UpdatedAt = DateTime.UtcNow;

		await dbContext.SaveChangesAsync(ct);

		return existItem;
	}
}
