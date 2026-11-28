using DevLabBlog.Domain.Entities;
using DevLabBlog.WebApi.Endpoints.Tags.Dto;

namespace DevLabBlog.WebApi.Endpoints.Tags.Mappings;

internal static class TagModelExtensions
{
    internal static TagDto ToDto(this Tag tag) =>
        new(tag.Id, tag.Name);
}