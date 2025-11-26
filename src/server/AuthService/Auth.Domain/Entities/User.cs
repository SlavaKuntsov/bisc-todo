using SharedLibrary.Domain.Enums;

namespace Auth.Domain.Entities;

public class User
{
	public Guid Id { get; set; }
	public string Email { get; set; } = string.Empty;
	public string PasswordHash { get; set; } = string.Empty;
	public Role Role { get; set; }
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public DateTime CreatedAt { get; set; }
	public DateTime UpdatedAt { get; set; }

	public virtual RefreshToken RefreshToken { get; set; } = null!;

	public User() { }

	public User(
		string email,
		string passwordHash,
		Role role,
		string firstName,
		string lastName)
	{
		Id = Guid.NewGuid();
		Email = email;
		PasswordHash = passwordHash;
		Role = role;
		FirstName = firstName;
		LastName = lastName;
		CreatedAt = DateTime.UtcNow;
		UpdatedAt = DateTime.UtcNow;
	}
}