using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Domain.Entities;
using NewsPortal.Domain.Enums;
using Xunit;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services;

public class NewsServiceGetBySlugTests : NewsServiceTestBase
{
    [Fact]
    public async Task GetBySlugAsync_WhenNewsDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        const string slug = "news-that-does-not-exist";

        _newsRepository
            .Setup(repository => repository.GetBySlugAsync(slug))
         .Returns(Task.FromResult<NewsEntity?>(null!));

        // Act
        var result = await _sut.GetBySlugAsync(slug, null, false);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

        _newsRepository.Verify(
            repository => repository.GetBySlugAsync(slug),
            Times.Once);
    }

    [Fact]
    public async Task GetBySlugAsync_WhenNewsIsPendingAndUserIsNotOwnerOrAdmin_ReturnsNotFound()
    {
        // Arrange
        const string slug = "test-news";

        var news = new NewsEntity
        {
            Id = 1,
            Title = "Test News",
            Content = "This is test news content.",
            Slug = slug,
            WriterId = 10,
            Status = NewsStatus.PendingReview
        };

        _newsRepository
            .Setup(repository => repository.GetBySlugAsync(slug))
            .ReturnsAsync(news);

        // Act
        var result = await _sut.GetBySlugAsync(slug, 20, false);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);
    }

    [Fact]
    public async Task GetBySlugAsync_WhenUserIsAdminAndNewsIsPending_ReturnsSuccess()
    {
        // Arrange
        const string slug = "test-news";

        var news = new NewsEntity
        {
            Id = 1,
            Title = "Test News",
            Content = "This is test news content.",
            Slug = slug,
            WriterId = 10,
            Status = NewsStatus.PendingReview
        };

        _newsRepository
            .Setup(repository => repository.GetBySlugAsync(slug))
            .ReturnsAsync(news);

        // Act
        var result = await _sut.GetBySlugAsync(slug, 20, true);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(news.Title, result.Data.Title);
        Assert.Equal(news.Slug, result.Data.Slug);
    }

    [Fact]
    public async Task GetBySlugAsync_WhenUserIsOwnerOfPendingNews_ReturnsSuccess()
    {
        // Arrange
        const string slug = "test-news";
        const int writerId = 10;

        var news = new NewsEntity
        {
            Id = 1,
            Title = "Test News",
            Content = "This is test news content.",
            Slug = slug,
            WriterId = writerId,
            Status = NewsStatus.PendingReview
        };

        _newsRepository
            .Setup(repository => repository.GetBySlugAsync(slug))
            .ReturnsAsync(news);

        // Act
        var result = await _sut.GetBySlugAsync(slug, writerId, false);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(news.Title, result.Data.Title);
        Assert.Equal(news.Slug, result.Data.Slug);
    }

    [Fact]
    public async Task GetBySlugAsync_WhenNewsIsPublishedAndUserIsNotOwnerOrAdmin_ReturnsSuccess()
    {
        // Arrange
        const string slug = "published-news";

        var news = new NewsEntity
        {
            Id = 1,
            Title = "Published News",
            Content = "This is test news content.",
            Slug = slug,
            WriterId = 10,
            Status = NewsStatus.Published
        };

        _newsRepository
            .Setup(repository => repository.GetBySlugAsync(slug))
            .ReturnsAsync(news);

        // Act
        var result = await _sut.GetBySlugAsync(slug, 20, false);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(news.Title, result.Data.Title);
        Assert.Equal(news.Slug, result.Data.Slug);
    }
}