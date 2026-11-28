using DevLabBlog.Application.Services.Interfaces;
using DevLabBlog.Domain.Contracts.Repositories;
using DevLabBlog.Domain.Contracts.Repositories.Models.Queries.Sections;
using DevLabBlog.Domain.Entities;

namespace DevLabBlog.Application.Services;

internal sealed class SectionService(ISectionRepository sectionRepository) : ISectionService
{
    public Task<SectionGetListQueryResult> GetListAsync(int pageSize,
        int pageNumber,
        CancellationToken cancellationToken = default)
    {
        var criteria = new SectionGetListQuery(pageSize, pageNumber);

        return sectionRepository.GetListAsync(criteria, cancellationToken);
    }

    public Task<Section?> GetOrDefaultByTagsAsync(IReadOnlyList<Guid> tagIds,
        CancellationToken cancellationToken = default)
    {
        return sectionRepository.GetOrDefaultByTagsAsync(tagIds, cancellationToken);
    }
}