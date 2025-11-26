using Todo.Domain.Enums;

namespace Todo.Domain.Entities;

public sealed class Item
{
	public Guid Id { get; set; }
	public Guid UserId { get; set; }
	public string Title { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public TodoStatus Status { get; set; }
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }

	public Item() { }

	public Item(Guid userId, string title, string description, TodoStatus status)
	{
		Id = Guid.NewGuid();
		UserId = userId;
		Title = title;
		Description = description;
		Status = status;
		CreatedAt = DateTime.UtcNow;
		UpdatedAt = DateTime.UtcNow;
	}
}
