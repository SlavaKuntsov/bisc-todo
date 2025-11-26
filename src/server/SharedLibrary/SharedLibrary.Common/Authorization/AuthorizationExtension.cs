using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SharedLibrary.Common.Enums;
using SharedLibrary.Common.Options;
using SharedLibrary.Domain.Enums;

namespace SharedLibrary.Common.Authorization;

public static class AuthorizationExtension
{
	public static IServiceCollection AddAuthorization(this IServiceCollection services, IConfiguration configuration)
	{
		services.Configure<JwtOptions>(configuration.GetSection(nameof(JwtOptions)));
		services.Configure<AuthorizationOptions>(configuration.GetSection(nameof(AuthorizationOptions)));

		var jwtOptions = configuration.GetSection(nameof(JwtOptions)).Get<JwtOptions>();

		services
			.AddAuthentication(o =>
			{
				o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				o.DefaultSignOutScheme = JwtBearerDefaults.AuthenticationScheme;
				o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
			})
			.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, o =>
			{
				o.RequireHttpsMetadata = true;
				o.SaveToken = true;

				o.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = false,
					ValidateAudience = false,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions!.SecretKey))
				};

				o.Events = new JwtBearerEvents
				{
					OnAuthenticationFailed = _ => Task.CompletedTask,
					OnTokenValidated = _ => Task.CompletedTask
				};
			});

		services.AddCors(o =>
		{
			o.AddDefaultPolicy(p =>
			{
				p.WithOrigins("http://localhost:5173");
				p.AllowAnyHeader();
				p.AllowAnyMethod();
				p.AllowCredentials();
			});
		});

		services
			 .AddAuthorizationBuilder()
			 .AddPolicy(
					Role.Admin.GetDescription(),
					policy =>
					{
						policy.RequireRole(Role.Admin.GetDescription());
						policy.AddRequirements(new ActiveAdminRequirment());
					})
			 .AddPolicy(
					Role.User.GetDescription(),
					policy =>
					{
						policy.RequireRole(Role.User.GetDescription());
					})
			 .AddPolicy(
					Role.All.GetDescription(),
					policy =>
					{
						policy.RequireRole(
							Role.Admin.GetDescription(),
							Role.User.GetDescription());
						policy.AddRequirements(new ActiveAdminRequirment());
					});

		services.AddScoped<IAuthorizationHandler, ActiveAdminHandler>();

		return services;
	}
}
