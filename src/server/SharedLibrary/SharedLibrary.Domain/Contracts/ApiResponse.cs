using System.Collections;

namespace SharedLibrary.Domain.Contracts;

public sealed record ApiResponse<T>(
	T? Data,
	string? Message = null,
	int? Total = null)
{
	public int? Total { get; init; } = Total ?? (Data is IEnumerable e ? e.Cast<object>().Count() : null);
}