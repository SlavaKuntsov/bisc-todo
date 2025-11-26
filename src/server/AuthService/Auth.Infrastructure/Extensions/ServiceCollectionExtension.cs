using Auth.Infrastructure.Auth.Abstractions;
using Auth.Infrastructure.Auth.Services;
using Microsoft.Extensions.DependencyInjection;
using SharedLibrary.Utilities.Abstractions;
using SharedLibrary.Utilities.Services;

namespace Auth.Infrastructure.Extensions;

public static class ServiceCollectionExtension
{
	public static IServiceCollection AddInfrastructure(this IServiceCollection services)
	{
		services.AddScoped<ICookieService, CookieService>();
		services.AddScoped<IJwtService, JwtService>();
		services.AddScoped<IPasswordHashService, PasswordHashService>();

		return services;
	}
}