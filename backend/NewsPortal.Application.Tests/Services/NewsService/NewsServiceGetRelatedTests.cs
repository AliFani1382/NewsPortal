using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Domain.Enums;
using Xunit;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services;

public class NewsServiceGetRelatedTests : NewsServiceTestBase
{
    [Fact]
    public async Task GetRelatedAsync_WhenNewsDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        const int newsId = 123;

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync((NewsEntity?)null);

        // Act
        var result = await _sut.GetRelatedAsync(newsId, 5);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

        _newsRepository.Verify(
            repository => repository.GetRelatedAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task GetRelatedAsync_WhenCountIsLessThanOne_UsesDefaultCount()
    {
        // Arrange
        const int newsId = 1;
        const int categoryId = 5;

        var news = CreateNews(newsId, categoryId);

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _newsRepository
            .Setup(repository => repository.GetRelatedAsync(newsId, categoryId, 5))
            .ReturnsAsync(new List<NewsEntity>());

        // Act
        var result = await _sut.GetRelatedAsync(newsId, 0);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        _newsRepository.Verify(
            repository => repository.GetRelatedAsync(newsId, categoryId, 5),
            Times.Once);
    }

    [Fact]
    public async Task GetRelatedAsync_WhenCountIsGreaterThanTwenty_UsesMaximumCount()
    {
        // Arrange
        const int newsId = 1;
        const int categoryId = 5;

        var news = CreateNews(newsId, categoryId);

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _newsRepository
            .Setup(repository => repository.GetRelatedAsync(newsId, categoryId, 20))
            .ReturnsAsync(new List<NewsEntity>());

        // Act
        var result = await _sut.GetRelatedAsync(newsId, 30);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        _newsRepository.Verify(
            repository => repository.GetRelatedAsync(newsId, categoryId, 20),
            Times.Once);
    }

    [Fact]
    public async Task GetRelatedAsync_WhenCountIsValid_UsesRequestedCount()
    {
        // Arrange
        const int newsId = 1;
        const int categoryId = 5;
        const int count = 10;

        var news = CreateNews(newsId, categoryId);

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _newsRepository
            .Setup(repository => repository.GetRelatedAsync(newsId, categoryId, count))
            .ReturnsAsync(new List<NewsEntity>());

        // Act
        var result = await _sut.GetRelatedAsync(newsId, count);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        _newsRepository.Verify(
            repository => repository.GetRelatedAsync(newsId, categoryId, count),
            Times.Once);
    }

    [Fact]
    public async Task GetRelatedAsync_WhenNoRelatedNewsExist_ReturnsEmptyList()
    {
        // Arrange
        const int newsId = 1;
        const int categoryId = 5;

        var news = CreateNews(newsId, categoryId);

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        _newsRepository
            .Setup(repository => repository.GetRelatedAsync(newsId, categoryId, 5))
            .ReturnsAsync(new List<NewsEntity>());

        // Act
        var result = await _sut.GetRelatedAsync(newsId, 5);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }

    //Helper Method
    private static NewsEntity CreateNews(int newsId, int categoryId)
    {
        return new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Slug = "test-news",
            Content = "This is test news content.",
            WriterId = 10,
            CategoryId = categoryId,
            Status = NewsStatus.Published
        };
    }
}