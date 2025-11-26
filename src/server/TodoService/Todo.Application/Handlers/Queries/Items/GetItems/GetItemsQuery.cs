using MediatR;
using SharedLibrary.Domain.Enums;
using Todo.Domain.Entities;

namespace Todo.Application.Handlers.Queries.Items.GetItems;

public sealed record GetItemsQuery(Guid? UserId, Role? Role) : IRequest<IList<Item>>;
