using DevLabBlog.Domain.Entities;
using DevLabBlog.Infrastructure.Data.Models;

namespace DevLabBlog.Infrastructure.Data.Mappings;

internal static class TagExtensions
{
    extension(TagDbModel model)
    {
        internal Tag ToEntity()
        {
            return new Tag
            {
                Id = model.Id,
                Name = model.Name
            };
        }
    }
}