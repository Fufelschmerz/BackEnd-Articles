using DevLabBlog.WebApi.Extensions;
using DevLabBlog.WebApi.Middlewares;
using FluentValidation;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

ConfigureServices(builder.Services, builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.ApplyMigrations();
    app.MapOpenApi();
    app.UseSwaggerUI(opt =>
    {
        opt.SwaggerEndpoint("/openapi/v1.json", "DevLabBlog.WebApi v1");
    });
}

app.UseRouting();

app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseEndpoints();

app.UseHttpsRedirection();

app.Run();

static void ConfigureServices(IServiceCollection services,
    IConfiguration configuration)
{
    services.ConfigureHttpJsonOptions(opt =>
        opt.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

    services.AddValidatorsFromAssemblyContaining<Program>(includeInternalTypes: true);

    services.AddOpenApi();

    DevLabBlog.Application.Module.ConfigureServices(services, configuration);
    DevLabBlog.Infrastructure.Module.ConfigureServices(services, configuration);
}