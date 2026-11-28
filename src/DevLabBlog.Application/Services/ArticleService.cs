using DevLabBlog.Application.Common.Data.Transaction;
using DevLabBlog.Application.Services.Interfaces;
using DevLabBlog.Domain.Common.Exceptions;
using DevLabBlog.Domain.Contracts.Repositories;
using DevLabBlog.Domain.Entities;
using System.Data;

namespace DevLabBlog.Application.Services;

public sealed class ArticleService(ISectionRepository sectionRepository,
    IArticleRepository articleRepository,
    ITransactionManager transactionManager,
    ITagRepository tagRepository) : IArticleService
{
    public async Task<Guid> CreateAsync(string name,
        IReadOnlyList<Guid> tagIds,
        CancellationToken cancellationToken = default)
    {
        using var transaction = await transactionManager.BeginTransactionAsync(IsolationLevel.RepeatableRead);

        try
        {
            var sectionId = await GetOrCreateSectionAsync(tagIds, cancellationToken);

            var article = new Article(name, sectionId);

            var id = await articleRepository.CreateAsync(article, cancellationToken);

            await transaction.CommitAsync();

            return id;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(Guid id,
        string name,
        IReadOnlyList<Guid> tagIds,
        CancellationToken cancellationToken = default)
    {
        using var transaction = await transactionManager.BeginTransactionAsync(IsolationLevel.RepeatableRead);

        try
        {
            var sectionId = await GetOrCreateSectionAsync(tagIds, cancellationToken);

            var articleUpdateCommand = new Article(name, sectionId)
            {
                Id = id
            };

            await articleRepository.UpdateAsync(articleUpdateCommand, cancellationToken);

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task<Guid> GetOrCreateSectionAsync(IReadOnlyList<Guid> tagIds,
        CancellationToken cancellationToken = default)
    {
        var sectionId = await sectionRepository.GetExistingSectionIdAsync(tagIds, cancellationToken);

        if (sectionId != null)
        {
            return sectionId.Value;
        }

        var tags = await tagRepository.GetListAsync(tagIds, cancellationToken);

        if (tags.Count == 0)
        {
            throw new ValidationException("Тэги не найдены");
        }

        var section = new Section(tags);
        return await sectionRepository.CreateAsync(section, cancellationToken);
    }
}