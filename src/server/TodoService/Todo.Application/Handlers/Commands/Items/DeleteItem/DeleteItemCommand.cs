using MediatR;

namespace Todo.Application.Handlers.Commands.Items.DeleteItem;

public sealed record DeleteItemCommand(Guid Id, Guid UserId) : IRequest;
