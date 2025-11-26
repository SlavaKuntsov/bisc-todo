using Todo.Domain.Enums;

namespace Todo.API.Contracts;

public record UpdateItemRequest(Guid Id, string Title, string Description, TodoStatus Status);