using System.Data;
using DevLabBlog.Application.Common.Data.Transaction;
using DevLabBlog.Application.Services;
using DevLabBlog.Domain.Common.Exceptions;
using DevLabBlog.Domain.Contracts.Repositories;
using DevLabBlog.Domain.Entities;
using NSubstitute;
using Xunit;

namespace DevLabBlog.UnitTests.Application.Services.Articles;

public sealed class ArticleServiceTests
{
    private readonly ISectionRepository _sectionRepository = Substitute.For<ISectionRepository>();
    private readonly IArticleRepository _articleRepository = Substitute.For<IArticleRepository>();
    private readonly ITransactionManager _transactionManager = Substitute.For<ITransactionManager>();
    private readonly ITagRepository _tagRepository = Substitute.For<ITagRepository>();

    private readonly ArticleService _service;

    public ArticleServiceTests()
    {
        _service = new ArticleService(
            _sectionRepository,
            _articleRepository,
            _transactionManager,
            _tagRepository
        );
    }

    [Fact]
    public async Task CreateAsync_CreatesArticle_WhenSectionExists()
    {
        // arrange
        var tagIds = new[]
        {
            Guid.NewGuid()
        };
        var sectionId = Guid.NewGuid();
        var articleId = Guid.NewGuid();
        var transaction = Substitute.For<ITransaction>();
        _transactionManager.BeginTransactionAsync(IsolationLevel.RepeatableRead).Returns(Task.FromResult(transaction));

        _sectionRepository.GetExistingSectionIdAsync(Arg.Any<IReadOnlyList<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(sectionId);

        _articleRepository.CreateAsync(Arg.Any<Article>(), Arg.Any<CancellationToken>())
            .Returns(articleId);

        // act
        var result = await _service.CreateAsync("Test Article", tagIds);

        // assert
        Assert.Equal(articleId, result);
        await transaction.Received(1).CommitAsync();
    }

    [Fact]
    public async Task CreateAsync_CreatesSection_WhenNotExists()
    {
        // arrange
        var tagIds = new[]
        {
            Guid.NewGuid()
        };
        var transaction = Substitute.For<ITransaction>();
        _transactionManager.BeginTransactionAsync(IsolationLevel.RepeatableRead).Returns(Task.FromResult(transaction));

        _sectionRepository.GetExistingSectionIdAsync(Arg.Any<IReadOnlyList<Guid>>(), Arg.Any<CancellationToken>())
            .Returns((Guid?)null);

        var tags = new List<Tag>
        {
            new()
            {
                Id = tagIds[0],
                Name = "tag1"
            }
        };

        _tagRepository.GetListAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(tags);

        var createdSectionId = Guid.NewGuid();
        _sectionRepository.CreateAsync(Arg.Any<Section>(), Arg.Any<CancellationToken>())
            .Returns(createdSectionId);

        var articleId = Guid.NewGuid();
        _articleRepository.CreateAsync(Arg.Any<Article>(), Arg.Any<CancellationToken>())
            .Returns(articleId);

        // act
        var result = await _service.CreateAsync("Test Article", tagIds);

        // assert
        Assert.Equal(articleId, result);
        await _sectionRepository.Received(1).CreateAsync(Arg.Any<Section>(), Arg.Any<CancellationToken>());
        await transaction.Received(1).CommitAsync();
    }

    [Fact]
    public async Task CreateAsync_ThrowsValidationException_WhenTagsNotFound()
    {
        // arrange
        var tagIds = new[]
        {
            Guid.NewGuid()
        };
        var transaction = Substitute.For<ITransaction>();
        _transactionManager.BeginTransactionAsync(IsolationLevel.RepeatableRead).Returns(Task.FromResult(transaction));

        _sectionRepository.GetExistingSectionIdAsync(Arg.Any<IReadOnlyList<Guid>>(), Arg.Any<CancellationToken>())
            .Returns((Guid?)null);

        _tagRepository.GetListAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(Array.Empty<Tag>());

        // act & assert
        await Assert.ThrowsAsync<ValidationException>(() => _service.CreateAsync("Test", tagIds));
        await transaction.Received(1).RollbackAsync();
    }

    [Fact]
    public async Task UpdateAsync_UpdatesArticle_WhenSectionExists()
    {
        // arrange
        var articleId = Guid.NewGuid();
        var sectionId = Guid.NewGuid();
        var tagIds = new[]
        {
            Guid.NewGuid()
        };
        var transaction = Substitute.For<ITransaction>();
        _transactionManager.BeginTransactionAsync(IsolationLevel.RepeatableRead).Returns(Task.FromResult(transaction));

        _sectionRepository.GetExistingSectionIdAsync(Arg.Any<IReadOnlyList<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(sectionId);

        // act
        await _service.UpdateAsync(articleId, "Updated Article", tagIds);

        // assert
        await _articleRepository.Received(1).UpdateAsync(
            Arg.Is<Article>(article => article.Id == articleId
                                       && article.Name == "Updated Article"
                                       && article.SectionId == sectionId),
            Arg.Any<CancellationToken>());
        await transaction.Received(1).CommitAsync();
    }

    [Fact]
    public async Task UpdateAsync_CreatesSection_WhenNotExists()
    {
        // arrange
        var articleId = Guid.NewGuid();
        var tagIds = new[]
        {
            Guid.NewGuid()
        };
        var transaction = Substitute.For<ITransaction>();
        _transactionManager.BeginTransactionAsync(IsolationLevel.RepeatableRead).Returns(Task.FromResult(transaction));

        _sectionRepository.GetExistingSectionIdAsync(Arg.Any<IReadOnlyList<Guid>>(), Arg.Any<CancellationToken>())
            .Returns((Guid?)null);

        var tags = new List<Tag>
        {
            new()
            {
                Id = tagIds[0],
                Name = "tag1"
            }
        };

        _tagRepository.GetListAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>())
            .Returns(tags);

        var createdSectionId = Guid.NewGuid();
        _sectionRepository.CreateAsync(Arg.Any<Section>(), Arg.Any<CancellationToken>())
            .Returns(createdSectionId);

        // act
        await _service.UpdateAsync(articleId, "Updated Article", tagIds);

        // assert
        await _sectionRepository.Received(1).CreateAsync(Arg.Any<Section>(), Arg.Any<CancellationToken>());
        await _articleRepository.Received(1).UpdateAsync(
            Arg.Is<Article>(article => article.Id == articleId
                                       && article.SectionId == createdSectionId),
            Arg.Any<CancellationToken>());
        await transaction.Received(1).CommitAsync();
    }
}