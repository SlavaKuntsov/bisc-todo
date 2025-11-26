namespace Auth.Infrastructure.Auth.Abstractions;

public interface IPasswordHashService
{
	public string Generate(string password);
	public bool Verify(string password, string hashedpassword);
}
