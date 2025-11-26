using Microsoft.EntityFrameworkCore;
using Todo.Domain.Entities;

namespace Todo.Application.Abstractions;

public interface IApplicationDbContext
{
	DbSet<Item> Items { get; set; }

	Task<int> SaveChangesAsync(CancellationToken ct = default);
}
