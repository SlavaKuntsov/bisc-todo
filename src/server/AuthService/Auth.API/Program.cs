using Auth.Infrastructure.Extensions;
using Auth.Persistence.Extensions;
using Common.Middlewares;
using SharedLibrary.Common.Authorization;
using SharedLibrary.Common.Common;
using SharedLibrary.Common.Swagger;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services
	.AddCommon()
	.AddExceptionHandler<GlobalExceptionHandler>()
	.AddAuthorization(configuration)
	.AddSwagger("AuthService");

services
	.AddApplication()
	.AddInfrastructure()
	.AddPersistence(configuration);

var app = builder.Build();

app.ApplyMigrations();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI(c =>
	{
		c.DefaultModelsExpandDepth(-1);
	});
}

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
