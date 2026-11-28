using DevLabBlog.Core.Services.Articles;
using DevLabBlog.Core.Services.Articles.Interfaces;
using DevLabBlog.Core.Services.Sections;
using DevLabBlog.Core.Services.Sections.Interfaces;
using DevLabBlog.Core.Services.Tags;
using DevLabBlog.Core.Services.Tags.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace DevLabBlog.Core;

public static class Module
{
    public static void RegisterIn(IServiceCollection services)
    {
        services.AddScoped<ITagService, TagService>();
        services.AddScoped<IArticleService, ArticleService>();
        services.AddScoped<ISectionService, SectionService>();
    }
}