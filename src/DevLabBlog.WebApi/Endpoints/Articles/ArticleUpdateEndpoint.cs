using DevLabBlog.Application.Services.Interfaces;
using DevLabBlog.WebApi.Common.Endpoints.Interfaces;
using DevLabBlog.WebApi.Endpoints.Articles.Requests;

namespace DevLabBlog.WebApi.Endpoints.Articles;

internal sealed class ArticleUpdateEndpoint : IEndpoint
{
    public void Add(IEndpointRouteBuilder endpointsBuilder)
    {
        endpointsBuilder.MapPut("v1/article", HandleAsync)
            .WithSummary("Обновить статью")
            .WithTags("Articles")
            .Produces(StatusCodes.Status200OK);
    }

    private static async Task<IResult> HandleAsync(ArticleUpdateRequest request,
        IArticleService articleService,
        CancellationToken cancellationToken)
    {
        await articleService.UpdateAsync(request.Id,
            request.Name,
            request.TagIds,
            cancellationToken);

        return Results.Ok();
    }
}
