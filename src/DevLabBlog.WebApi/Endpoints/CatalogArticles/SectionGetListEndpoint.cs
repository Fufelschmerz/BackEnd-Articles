using DevLabBlog.Application.Services.Interfaces;
using DevLabBlog.WebApi.Common.Endpoints.Interfaces;
using DevLabBlog.WebApi.Endpoints.CatalogArticles.Mappings;
using DevLabBlog.WebApi.Endpoints.CatalogArticles.Requests;
using DevLabBlog.WebApi.Endpoints.CatalogArticles.Responses;

namespace DevLabBlog.WebApi.Endpoints.CatalogArticles;

internal sealed class SectionGetListEndpoint : IEndpoint
{
    public void Add(IEndpointRouteBuilder endpointsBuilder)
    {
        endpointsBuilder.MapGet("v1/article/catalog", HandleAsync)
            .WithSummary("Получить разделы")
            .WithTags("Catalog");
    }

    private static async Task<IResult> HandleAsync([AsParameters] SectionGetListRequest request,
        ISectionService sectionService,
        CancellationToken cancellationToken)
    {
        var queryResult = await sectionService.GetListAsync(request.PageSize,
            request.PageNumber,
            cancellationToken);

        var dtos = queryResult.Items.Select(s => s.ToListItemDto());

        var response = new SectionGetListResponse(queryResult.Number,
            queryResult.Size,
            queryResult.Total,
            dtos);

        return Results.Ok(response);
    }
}
