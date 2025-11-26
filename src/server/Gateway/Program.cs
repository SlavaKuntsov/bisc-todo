using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.OpenApi.Models;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.SetBasePath(builder.Environment.ContentRootPath)
	.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true)
	.AddEnvironmentVariables();

builder.Services.AddControllers();

builder.Services.AddOcelot(builder.Configuration);

builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo { Title = "Services Gateway", Version = "v1" });
});

builder.Services.AddSwaggerForOcelot(builder.Configuration);

builder.Services.AddCors(o =>
{
	o.AddDefaultPolicy(p =>
	{
		p.WithOrigins("http://localhost:5173");
		p.AllowAnyHeader();
		p.AllowAnyMethod();
		p.AllowCredentials();
	});
});

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
	ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

app.UseSwagger();
app.UseCors();

await app.UseSwaggerForOcelotUI(opt => opt.PathToSwaggerGenerator = "/swagger/docs").UseOcelot();

app.Run();