using DevLabBlog.Domain.Contracts.Repositories;
using DevLabBlog.WebApi.Common.Endpoints.Interfaces;

namespace DevLabBlog.WebApi.Endpoints.Articles;

internal sealed class ArticleDeleteEndpoint : IEndpoint
{
    public void Add(IEndpointRouteBuilder endpointsBuilder)
    {
        endpointsBuilder.MapDelete("v1/article/{id}", HandleAsync)
            .WithSummary("Удалить статью")
            .WithTags("Articles")
            .Produces(StatusCodes.Status200OK);
    }

    private static async Task<int> HandleAsync(Guid id,
        IArticleRepository articleRepository,
        CancellationToken cancellationToken)
    {
        return await articleRepository.DeleteAsync(id, cancellationToken);
    }
}