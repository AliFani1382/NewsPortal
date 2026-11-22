using Moq;
using NewsPortal.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using NewsEntity = NewsPortal.Domain.Entities.News;
namespace NewsPortal.Application.Tests.Services;

public class NewsServiceIncrementVewCountTests : NewsServiceTestBase
{
    [Fact]
    public async Task IncrementViewCountAsunc_WhenNewsDoesNotExist_ReturnsNotfound()
    {
        //Arrange

        const int newsId = 123;

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .Returns(Task.FromResult<NewsEntity?>(null!));

        //Act
        var result = await _sut.IncrementViewCountAsync(newsId);

        //Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

        _newsRepository.Verify(
            repository => repository.IncrementViewCountAsync(newsId),
            Times.Never);
    }
    [Fact]
    public async Task IncrementViewCountAsync_WhenNewsExist_IncrementViewCountAndReturnsSuccess()
    {
        //Arrange
        const int newsId = 1;

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Slug = "test-news",
            Content = "This is test news content.",
            WriterId = 10,
            Status = Domain.Enums.NewsStatus.Published
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        //Act
        var result = await _sut.IncrementViewCountAsync(newsId);

        //Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);

        _newsRepository.Verify(
            repository => repository.IncrementViewCountAsync(newsId),
            Times.Once);
    }

}



       

