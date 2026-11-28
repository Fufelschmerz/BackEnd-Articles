using DevLabBlog.Application.Services.Interfaces;
using DevLabBlog.WebApi.Common.Endpoints.Interfaces;
using DevLabBlog.WebApi.Endpoints.Articles.Requests;

namespace DevLabBlog.WebApi.Endpoints.Articles;

internal sealed class ArticleCreateEndpoint : IEndpoint
{
    public void Add(IEndpointRouteBuilder endpointsBuilder)
    {
        endpointsBuilder.MapPost("v1/article", HandleAsync)
            .WithSummary("Создание статьи")
            .WithTags("Articles");
    }

    private static async Task<Guid> HandleAsync(ArticleCreateRequest request,
        IArticleService articleService,
        CancellationToken cancellationToken)
    {
        var id = await articleService.CreateAsync(request.Name,
            request.TagIds,
            cancellationToken);

        return id;
    }
}