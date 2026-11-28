using DevLabBlog.Domain.Contracts.Repositories;
using DevLabBlog.Domain.Entities;
using DevLabBlog.WebApi.Common.Endpoints.Filters;
using DevLabBlog.WebApi.Common.Endpoints.Interfaces;
using DevLabBlog.WebApi.Endpoints.Tags.Requests;

namespace DevLabBlog.WebApi.Endpoints.Tags;

internal sealed class TagCreateEndpoint : IEndpoint
{
    public void Add(IEndpointRouteBuilder endpointsBuilder)
    {
        endpointsBuilder.MapPost("v1/tag", HandleAsync)
            .WithSummary("Создание тэга")
            .AddEndpointFilter<ValidationFilter<TagCreateRequest>>()
            .WithTags("Tags");
    }

    private static async Task<Guid> HandleAsync(TagCreateRequest request,
        ITagRepository tagRepository,
        CancellationToken cancellationToken)
    {
        var tag = new Tag
        {
            Name = request.Name,
        };

        var id = await tagRepository.CreateAsync(tag, cancellationToken);

        return id;
    }
}