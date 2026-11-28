using DevLabBlog.WebApi.Endpoints.CatalogArticles.Dto;

namespace DevLabBlog.WebApi.Endpoints.CatalogArticles.Responses;

/// <summary>
///     Ответ на получение раздела
/// </summary>
/// <param name="Section">Раздел</param>
public sealed record SectionGetResponse(SectionDto Section);