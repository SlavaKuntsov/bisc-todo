using Auth.Application.Handlers.Commands.Auth.Registration;
using Auth.Application.Handlers.Commands.Tokens.GenerateTokens;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Persistence.Extensions;

public static class ServiceCollectionExtension
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		services.AddMediatR(cfg =>
		{
			cfg.RegisterServicesFromAssemblyContaining<GenerateTokensCommandHandler>();
		});

		services.AddValidatorsFromAssemblyContaining<RegistrationCommandValidator>();

		return services;
	}
}
