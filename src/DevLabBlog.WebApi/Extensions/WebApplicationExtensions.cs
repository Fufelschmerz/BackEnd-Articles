using DevLabBlog.Infrastructure.Data;
using DevLabBlog.WebApi.Endpoints;

namespace DevLabBlog.WebApi.Extensions;

internal static class WebApplicationExtensions
{
    extension(WebApplication app)
    {
        internal void ApplyMigrations()
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.ApplyMigrations();
        }

        internal void UseEndpoints()
        {
            var endpointsBuilder = app.MapGroup("api");
            EndpointsProvider.AddEndpoints(endpointsBuilder);
        }
    }
}