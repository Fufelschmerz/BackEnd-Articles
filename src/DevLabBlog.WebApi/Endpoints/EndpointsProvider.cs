using DevLabBlog.WebApi.Common.Endpoints.Extensions;
using DevLabBlog.WebApi.Endpoints.Articles;
using DevLabBlog.WebApi.Endpoints.CatalogArticles;
using DevLabBlog.WebApi.Endpoints.Tags;

namespace DevLabBlog.WebApi.Endpoints;

internal static class EndpointsProvider
{
    internal static void AddEndpoints(RouteGroupBuilder endpointsBuilder)
    {
        AddTagEndpoints(endpointsBuilder);
        AddArticleEndpoints(endpointsBuilder);
        AddCatalogEndpoints(endpointsBuilder);
    }

    private static void AddTagEndpoints(RouteGroupBuilder endpointsBuilder)
    {
        endpointsBuilder.Add<TagCreateEndpoint>();
        endpointsBuilder.Add<TagGetListEndpoint>();
    }

    private static void AddArticleEndpoints(RouteGroupBuilder endpointsBuilder)
    {
        endpointsBuilder.Add<ArticleCreateEndpoint>();
        endpointsBuilder.Add<ArticleDeleteEndpoint>();
        endpointsBuilder.Add<ArticleGetByIdEndpoint>();
        endpointsBuilder.Add<ArticleUpdateEndpoint>();
    }

    private static void AddCatalogEndpoints(RouteGroupBuilder endpointsBuilder)
    {
        endpointsBuilder.Add<SectionGetByTagsEndpoint>();
        endpointsBuilder.Add<SectionGetListEndpoint>();
    }
}