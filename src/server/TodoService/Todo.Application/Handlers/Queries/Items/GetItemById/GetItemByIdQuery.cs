using MediatR;
using Todo.Domain.Entities;

namespace Todo.Application.Handlers.Queries.Items.GetItemById;

public sealed record GetItemByIdQuery(Guid Id, Guid UserId) : IRequest<Item>;
