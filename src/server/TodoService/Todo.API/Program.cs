using Common.Middlewares;
using SharedLibrary.Common.Authorization;
using SharedLibrary.Common.Common;
using SharedLibrary.Common.Swagger;
using SharedLibrary.Utilities.Abstractions;
using SharedLibrary.Utilities.Services;
using Todo.Persistence.Extensions;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

services
	.AddApplication()
	.AddPersistence(configuration);

services
	.AddCommon()
	.AddExceptionHandler<GlobalExceptionHandler>()
	.AddAuthorization(configuration)
	.AddSwagger("TodoService");

services.AddScoped<ICookieService, CookieService>();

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
