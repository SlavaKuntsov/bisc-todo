using Microsoft.Extensions.DependencyInjection;
using Todo.Application.Handlers.Commands.Items.CreateItem;

namespace Todo.Persistence.Extensions;

public static class ServiceCollectionExtension
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		services.AddMediatR(cfg =>
		{
			cfg.RegisterServicesFromAssemblyContaining<CreateItemCommandHandler>();
		});

		return services;
	}
}
