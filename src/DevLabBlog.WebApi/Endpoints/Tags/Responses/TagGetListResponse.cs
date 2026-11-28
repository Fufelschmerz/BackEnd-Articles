using DevLabBlog.WebApi.Endpoints.Tags.Dto;

namespace DevLabBlog.WebApi.Endpoints.Tags.Responses;

/// <summary>
///     Список найденных тэгов
/// </summary>
/// <param name="Tags">Список тэгов</param>
public sealed record TagGetListResponse(IEnumerable<TagDto> Tags);