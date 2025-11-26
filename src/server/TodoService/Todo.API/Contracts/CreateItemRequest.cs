using Todo.Domain.Enums;

namespace Todo.API.Contracts;

public record CreateItemRequest(string Title, string Description, TodoStatus Status);