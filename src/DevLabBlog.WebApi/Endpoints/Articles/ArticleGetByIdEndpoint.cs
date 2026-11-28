using DevLabBlog.Domain.Common.Exceptions;
using DevLabBlog.Domain.Contracts.Repositories;
using DevLabBlog.WebApi.Common.Endpoints.Interfaces;
using DevLabBlog.WebApi.Endpoints.Articles.Dto;
using DevLabBlog.WebApi.Endpoints.Articles.Mappings;

namespace DevLabBlog.WebApi.Endpoints.Articles;

internal sealed class ArticleGetByIdEndpoint : IEndpoint
{
    public void Add(IEndpointRouteBuilder endpointsBuilder)
    {
        endpointsBuilder.MapGet("v1/article/{id}", HandleAsync)
            .WithSummary("Получить статью по Id")
            .WithTags("Articles")
            .Produces(StatusCodes.Status404NotFound);
    }

    private static async Task<ArticleDto> HandleAsync(Guid id,
        IArticleRepository articleRepository,
        CancellationToken cancellationToken)
    {
        var article = await articleRepository.GetOrDefaultByIdAsync(id, cancellationToken) ??
                      throw new EntityNotFoundException($"Статья с id: {id} не найдена");

        var dto = article.ToDto();
        return dto;
    }
}