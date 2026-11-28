using DevLabBlog.Domain.Contracts.Repositories;
using DevLabBlog.Domain.Contracts.Repositories.Models.Queries.Tags;
using DevLabBlog.WebApi.Common.Endpoints.Filters;
using DevLabBlog.WebApi.Common.Endpoints.Interfaces;
using DevLabBlog.WebApi.Endpoints.Tags.Mappings;
using DevLabBlog.WebApi.Endpoints.Tags.Requests;
using DevLabBlog.WebApi.Endpoints.Tags.Responses;

namespace DevLabBlog.WebApi.Endpoints.Tags;

internal sealed class TagGetListEndpoint : IEndpoint
{
    public void Add(IEndpointRouteBuilder endpointsBuilder)
    {
        endpointsBuilder.MapGet("v1/tag", HandleAsync)
            .WithSummary("Получить список тэгов")
            .AddEndpointFilter<ValidationFilter<TagGetListRequest>>()
            .WithTags("Tags");
    }

    private static async Task<TagGetListResponse> HandleAsync([AsParameters] TagGetListRequest request,
        ITagRepository tagRepository,
        CancellationToken cancellationToken)
    {
        var query = new TagGetListQuery(request.Name,
            request.Count ?? 10);

        var tags = await tagRepository.GetListAsync(query, cancellationToken);

        var dtos = tags.Select(t => t.ToDto()).ToList();

        var response = new TagGetListResponse(dtos);

        return response;
    }
}