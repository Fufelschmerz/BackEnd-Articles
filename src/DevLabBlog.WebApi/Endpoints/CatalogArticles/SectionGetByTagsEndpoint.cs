using DevLabBlog.Application.Services.Interfaces;
using DevLabBlog.WebApi.Common.Endpoints.Interfaces;
using DevLabBlog.WebApi.Endpoints.CatalogArticles.Mappings;
using DevLabBlog.WebApi.Endpoints.CatalogArticles.Requests;
using DevLabBlog.WebApi.Endpoints.CatalogArticles.Responses;

namespace DevLabBlog.WebApi.Endpoints.CatalogArticles;

internal sealed class SectionGetByTagsEndpoint : IEndpoint
{
    public void Add(IEndpointRouteBuilder endpointsBuilder)
    {
        endpointsBuilder.MapPost("v1/article/catalog/section", HandleAsync)
            .WithSummary("Получить раздел по списку тэгов")
            .WithTags("Catalog")
            .Produces(StatusCodes.Status204NoContent);
    }

    private static async Task<IResult> HandleAsync(SectionGetRequest request,
        ISectionService sectionService,
        CancellationToken cancellationToken)
    {
        var section = await sectionService.GetOrDefaultByTagsAsync(request.TagIds,
            cancellationToken);

        if (section is null)
        {
            return Results.NoContent();
        }

        var response = new SectionGetResponse(section.ToDto());

        return Results.Ok(response);
    }
}
