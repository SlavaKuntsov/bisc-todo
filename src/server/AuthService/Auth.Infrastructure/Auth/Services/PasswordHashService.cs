using Auth.Infrastructure.Auth.Abstractions;

namespace Auth.Infrastructure.Auth.Services;

public class PasswordHashService : IPasswordHashService
{
	public string Generate(string password)
	{
		return BCrypt.Net.BCrypt.EnhancedHashPassword(password);
	}

	public bool Verify(string password, string hashedpassword)
	{
		return BCrypt.Net.BCrypt.EnhancedVerify(password, hashedpassword);
	}
}
