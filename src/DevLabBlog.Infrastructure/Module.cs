using DevLabBlog.Application.Common.Data.AdvisoryLock;
using DevLabBlog.Application.Common.Data.Transaction;
using DevLabBlog.Domain.Contracts.Repositories;
using DevLabBlog.Infrastructure.Data;
using DevLabBlog.Infrastructure.Data.AdvisoryLock;
using DevLabBlog.Infrastructure.Data.Repositories;
using DevLabBlog.Infrastructure.Data.Transaction;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DevLabBlog.Infrastructure;

public static class Module
{
    public static void ConfigureServices(IServiceCollection services,
        IConfiguration configuration)
    {
        AddDataBaseInfrastructure(services, configuration);
        AddRepositories(services);
    }

    private static void AddDataBaseInfrastructure(IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(options => options
            .UseNpgsql(connectionString)
            .UseSnakeCaseNamingConvention());

        services.AddScoped<IAdvisoryLockFactory, AdvisoryLockFactory>();
        services.AddScoped<ITransactionManager, TransactionManager>();
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<ISectionRepository, SectionRepository>();
    }
}