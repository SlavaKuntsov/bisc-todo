using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Todo.Domain.Entities;
using Todo.Domain.Enums;

namespace Todo.Persistence.Configurations;

public class ItemConfiguration : IEntityTypeConfiguration<Item>
{
	public void Configure(EntityTypeBuilder<Item> builder)
	{
		builder.HasKey(t => t.Id);

		builder.Property(t => t.Title)
			.HasMaxLength(100);

		builder.Property(t => t.Description);

		builder.Property(t => t.Status)
			.HasConversion(
				status => status.ToString(),
				value => Enum.Parse<TodoStatus>(value)
			);

		builder.Property(t => t.CreatedAt)
			.IsRequired();
	}
}
