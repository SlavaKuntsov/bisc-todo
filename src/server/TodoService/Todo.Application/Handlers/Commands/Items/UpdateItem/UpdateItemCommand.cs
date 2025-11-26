using MediatR;
using Todo.Domain.Entities;
using Todo.Domain.Enums;

namespace Todo.Application.Handlers.Commands.Items.UpdateItem;

public sealed record UpdateItemCommand(Guid UserId, Guid Id, string Title, string Descriptin, TodoStatus Status) : IRequest<Item>;
