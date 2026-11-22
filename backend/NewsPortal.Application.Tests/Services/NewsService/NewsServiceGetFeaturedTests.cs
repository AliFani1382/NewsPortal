using Moq;
using NewsPortal.Application.Common;
using Xunit;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services;

public class NewsServiceGetFeaturedTests : NewsServiceTestBase
{
    [Fact]
    public async Task GetFeaturedAsync_WhenCountIsLessThanOne_UsesDefaultCount()
    {
        // Arrange
        const int count = 0;

        IReadOnlyList<NewsEntity> emptyNews = new List<NewsEntity>();

        _newsRepository
            .Setup(repository => repository.GetFeaturedAsync(5))
            .ReturnsAsync(emptyNews);

        // Act
        var result = await _sut.GetFeaturedAsync(count);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        _newsRepository.Verify(
            repository => repository.GetFeaturedAsync(5),
            Times.Once);
    }

    [Fact]
    public async Task GetFeaturedAsync_WhenCountIsGreaterThanTwenty_UsesMaximumCount()
    {
        // Arrange
        const int count = 30;

        IReadOnlyList<NewsEntity> emptyNews = new List<NewsEntity>();

        _newsRepository
            .Setup(repository => repository.GetFeaturedAsync(20))
            .ReturnsAsync(emptyNews);

        // Act
        var result = await _sut.GetFeaturedAsync(count);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        _newsRepository.Verify(
            repository => repository.GetFeaturedAsync(20),
            Times.Once);
    }

    [Fact]
    public async Task GetFeaturedAsync_WhenCountIsValid_UsesRequestedCount()
    {
        // Arrange
        const int count = 10;

        IReadOnlyList<NewsEntity> emptyNews = new List<NewsEntity>();

        _newsRepository
            .Setup(repository => repository.GetFeaturedAsync(count))
            .ReturnsAsync(emptyNews);

        // Act
        var result = await _sut.GetFeaturedAsync(count);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);

        _newsRepository.Verify(
            repository => repository.GetFeaturedAsync(count),
            Times.Once);
    }

    [Fact]
    public async Task GetFeaturedAsync_WhenNoFeaturedNewsExist_ReturnsEmptyList()
    {
        // Arrange
        const int count = 5;

        IReadOnlyList<NewsEntity> emptyNews = new List<NewsEntity>();

        _newsRepository
            .Setup(repository => repository.GetFeaturedAsync(count))
            .ReturnsAsync(emptyNews);

        // Act
        var result = await _sut.GetFeaturedAsync(count);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Empty(result.Data);
    }
}