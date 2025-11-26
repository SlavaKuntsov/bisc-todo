using MediatR;
using Todo.Application.Abstractions;
using Todo.Domain.Entities;

namespace Todo.Application.Handlers.Commands.Items.CreateItem;

public sealed class CreateItemCommandHandler(IApplicationDbContext dbContext)
	: IRequestHandler<CreateItemCommand, Guid>
{
	public async Task<Guid> Handle(CreateItemCommand request, CancellationToken ct = default)
	{
		var entity = new Item(request.UserId, request.Title, request.Descriptin, request.Status);

		await dbContext.Items.AddAsync(entity, ct);
		await dbContext.SaveChangesAsync(ct);

		return entity.Id;
	}
}
