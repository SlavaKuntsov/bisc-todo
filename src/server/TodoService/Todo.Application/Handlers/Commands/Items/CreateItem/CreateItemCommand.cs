using MediatR;
using Todo.Domain.Enums;

namespace Todo.Application.Handlers.Commands.Items.CreateItem;

public sealed record CreateItemCommand(Guid UserId, string Title, string Descriptin, TodoStatus Status) : IRequest<Guid>;
