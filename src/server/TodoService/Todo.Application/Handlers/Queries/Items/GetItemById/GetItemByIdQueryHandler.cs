using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.Application.Abstractions;
using Todo.Domain.Entities;

namespace Todo.Application.Handlers.Queries.Items.GetItemById;

public sealed class GetItemByIdQueryHandler(IApplicationDbContext dbContext)
	: IRequestHandler<GetItemByIdQuery, Item>
{
	public async Task<Item> Handle(GetItemByIdQuery request, CancellationToken ct = default)
	{
		var item = await dbContext.Items
			.AsNoTracking()
			.Where(x => x.UserId == request.UserId && x.Id == request.Id)
			.FirstOrDefaultAsync(ct)
			?? throw new NotFoundException($"Todo item with id {request.Id} doesn't exist.");

		return item;
	}
}
