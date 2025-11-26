using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Todo.Application.Abstractions;

namespace Todo.Persistence.Extensions;

public static class ServiceCollectionExtension
{
	public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
	{
		services.AddDbContextPool<IApplicationDbContext, ApplicationDbContext>(options =>
		{
			options.UseSqlite(configuration.GetConnectionString(nameof(ApplicationDbContext)));
			options.UseSnakeCaseNamingConvention();

		});

		return services;
	}
}
