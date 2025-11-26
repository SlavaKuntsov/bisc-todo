using Asp.Versioning;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace SharedLibrary.Common.Swagger;

public static class SwaggerExtension
{
	public static IServiceCollection AddSwagger(this IServiceCollection services, string swaggerDocName)
	{
		var apiVersioningBuilder = services.AddApiVersioning(o =>
		{
			o.AssumeDefaultVersionWhenUnspecified = true;
			o.DefaultApiVersion = new ApiVersion(1, 0);
			o.ReportApiVersions = true;
			o.ApiVersionReader = new UrlSegmentApiVersionReader();
		});

		apiVersioningBuilder.AddApiExplorer(o =>
		{
			o.GroupNameFormat = "'v'VVV";
			o.SubstituteApiVersionInUrl = true;
		});

		services.AddSwaggerGen(o =>
		{
			o.CustomSchemaIds(type => type.ToString());

			o.SwaggerDoc("v1", new OpenApiInfo
			{
				Title = swaggerDocName,
				Version = "v1"
			});

			o.AddSecurityDefinition(
				"Bearer",
				new OpenApiSecurityScheme
				{
					Name = "Authorization",
					In = ParameterLocation.Header,
					Type = SecuritySchemeType.Http,
					Scheme = "Bearer",
					BearerFormat = "JWT",
					Description = "Введите токен JWT в формате `Bearer {токен}`"
				});

			o.AddSecurityRequirement(
				new OpenApiSecurityRequirement
				{
					{
						new OpenApiSecurityScheme
						{
							Reference = new OpenApiReference
							{
								Type = ReferenceType.SecurityScheme,
								Id = "Bearer"
							}
						},
						Array.Empty<string>()
					}
				});
		});

		return services;
	}
}
