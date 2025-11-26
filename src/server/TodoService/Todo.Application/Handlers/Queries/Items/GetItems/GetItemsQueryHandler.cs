using MediatR;
using Microsoft.EntityFrameworkCore;
using SharedLibrary.Domain.Enums;
using Todo.Application.Abstractions;
using Todo.Domain.Entities;

namespace Todo.Application.Handlers.Queries.Items.GetItems;

public sealed class GetItemsQueryHandler(IApplicationDbContext dbContext)
	: IRequestHandler<GetItemsQuery, IList<Item>>
{
	public async Task<IList<Item>> Handle(GetItemsQuery request, CancellationToken ct = default)
	{
		if (request.UserId is null && request.Role is null || request.Role is Role.Admin)
		{
			return await dbContext.Items
				.AsNoTracking()
				.ToListAsync(ct);
		}

		return await dbContext.Items
			.AsNoTracking()
			.Where(x => x.UserId == request.UserId)
			.ToListAsync(ct);
	}
}
