using DevLabBlog.Domain.Contracts.Repositories.Models.Queries.Sections;
using DevLabBlog.Domain.Entities;

namespace DevLabBlog.Domain.Contracts.Repositories;

/// <summary>
///     Репозиторий для работы с разделами
/// </summary>
public interface ISectionRepository
{
    Task<Guid> CreateAsync(Section section,
        CancellationToken cancellationToken = default);

    Task<SectionGetListQueryResult> GetListAsync(SectionGetListQuery criteria,
        CancellationToken cancellationToken = default);

    Task<Section?> GetOrDefaultByTagsAsync(IReadOnlyList<Guid> tagIds,
        CancellationToken cancellationToken = default);

    Task<Guid?> GetExistingSectionIdAsync(IReadOnlyList<Guid> tagIds,
        CancellationToken cancellationToken = default);
}