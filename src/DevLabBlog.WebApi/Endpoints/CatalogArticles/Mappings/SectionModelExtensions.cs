using DevLabBlog.Domain.Entities;
using DevLabBlog.WebApi.Endpoints.Articles.Mappings;
using DevLabBlog.WebApi.Endpoints.CatalogArticles.Dto;
using DevLabBlog.WebApi.Endpoints.Tags.Mappings;

namespace DevLabBlog.WebApi.Endpoints.CatalogArticles.Mappings;

internal static class SectionModelExtensions
{
    extension(Section section)
    {
        internal SectionDto ToDto()
        {
            var articles = section.Articles.Select(a => a.ToListItemDto());

            var tags = section.Tags.Select(t => t.ToDto());

            var dto = new SectionDto(section.Id,
                section.Name,
                articles,
                tags);

            return dto;
        }

        internal SectionListItemDto ToListItemDto()
        {
            var dto = new SectionListItemDto(section.Id,
                section.Name,
                section.Articles.Count);

            return dto;
        }
    }
}