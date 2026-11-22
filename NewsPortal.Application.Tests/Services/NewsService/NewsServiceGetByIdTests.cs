using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Domain.Entities;
using NewsPortal.Domain.Enums;
using Xunit;
using NewsEntity = NewsPortal.Domain.Entities.News;
namespace NewsPortal.Application.Tests.Services;

public class NewsServiceGetByIdTests : NewsServiceTestBase
{
    [Fact]
    public async Task GetByIdAsync_WhenNewsDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        const int newsId = 123;

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
          .Returns(Task.FromResult<NewsEntity?>(null!));

        // Act
        var result = await _sut.GetByIdAsync(newsId, null, false);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

        _newsRepository.Verify(
            repository => repository.GetByIdAsync(newsId),
            Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNewsIsPendingAndUserIsNotOwnerOrAdmin_ReturnsNotFound()
    {
        // Arrange
        const int newsId = 1;

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Content = "This is test news content.",
            Slug = "test-news",
            WriterId = 10,
            Status = NewsStatus.PendingReview
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        // Act
        var result = await _sut.GetByIdAsync(newsId, 20, false);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);
    }

    [Fact]
    public async Task GetByIdAsync_WhenUserIsOwnerOfPendingNews_ReturnsSuccess()
    {
        // Arrange
        const int newsId = 1;
        const int writerId = 10;

        var news = new NewsEntity
        { 
            Id = newsId,
            Title = "Test News",
            Content = "This is test news content.",
            Slug = "test-news",
            WriterId = writerId,
            Status = NewsStatus.PendingReview
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        // Act
        var result = await _sut.GetByIdAsync(newsId, writerId, false);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(news.Title, result.Data.Title);
        Assert.Equal(news.Slug, result.Data.Slug);
    }

    [Fact]
    public async Task GetByIdAsync_WhenUserIsAdminAndNewsIsPending_ReturnsSuccess()
    {
        // Arrange
        const int newsId = 1;

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Content = "This is test news content.",
            Slug = "test-news",
            WriterId = 10,
            Status = NewsStatus.PendingReview
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        // Act
        var result = await _sut.GetByIdAsync(newsId, 20, true);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(news.Title, result.Data.Title);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNewsIsPublishedAndUserIsNotOwnerOrAdmin_ReturnsSuccess()
    {
        // Arrange
        const int newsId = 1;

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Published News",
            Content = "This is test news content.",
            Slug = "published-news",
            WriterId = 10,
            Status = NewsStatus.Published
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        // Act
        var result = await _sut.GetByIdAsync(newsId, 20, false);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(news.Title, result.Data.Title);
        Assert.Equal(news.Slug, result.Data.Slug);
    }
    [Fact]
    public async Task GetByIdAsync_WhenNewsHasRelatedData_ReturnsCompleteNewsDto()
    {
        // Arrange
        int newsId = 100;

        var category = new Category
        {
            Id = 1,
            Name = "Technology",
            Slug = "technology"
        };

        var city = new City
        {
            Id = 2,
            Name = "Tehran",
            Slug = "tehran"
        };

        var writer = new User(
            "ali",
            "ali@example.com",
            "password",
            "Ali Fani",
            2);

        var tag1 = new Tag
        {
            Id = 10,
            Name = "Programming",
            Slug = "programming"
        };

        var tag2 = new Tag
        {
            Id = 11,
            Name = "DotNet",
            Slug = "dotnet"
        };

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Slug = "test-news",
            Content = "Test Content",
            Status = NewsStatus.Published,

            CategoryId = category.Id,
            Category = category,

            CityId = city.Id,
            City = city,

            WriterId = writer.Id,
            Writer = writer,

            NewsTags =
            [
                new NewsTag
            {
                TagId = tag1.Id,
                Tag = tag1
            },
            new NewsTag
            {
                TagId = tag2.Id,
                Tag = tag2
            }
            ],

            NewsImages =
            [
                new NewsImage(0, "image3.jpg", 2)
            {
                Id = 30
            },
            new NewsImage(0, "image2.jpg", 1)
            {
                Id = 20
            },
            new NewsImage(0, "image1.jpg", 1)
            {
                Id = 10
            }
            ]
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);
        // Act
        var result = await _sut.GetByIdAsync(
            newsId,
            null,
            false);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Data);
        Assert.Equal(newsId, result.Data.Id);
        Assert.Equal("Test News", result.Data.Title);
        Assert.Equal("test-news", result.Data.Slug);
        Assert.Equal("Test Content", result.Data.Content);
        Assert.Equal(
            NewsStatus.Published.ToString(),
            result.Data.Status);

       
        Assert.Equal(category.Id, result.Data.CategoryId);
        Assert.Equal("Technology", result.Data.CategoryName);

       
        Assert.Equal(city.Id, result.Data.CityId);
        Assert.Equal("Tehran", result.Data.CityName);

        Assert.Equal(writer.Id, result.Data.WriterId);
        Assert.Equal("ali", result.Data.WriterName);

        
        Assert.Equal(2, result.Data.Tags.Count);

        Assert.Contains(
            result.Data.Tags,
            tag => tag.Id == 10 &&
                   tag.Name == "Programming" &&
                   tag.Slug == "programming");

        Assert.Contains(
            result.Data.Tags,
            tag => tag.Id == 11 &&
                   tag.Name == "DotNet" &&
                   tag.Slug == "dotnet");

        Assert.Equal(3, result.Data.Images.Count);

        Assert.Equal("image1.jpg", result.Data.Images[0].ImagePath);
        Assert.Equal("image2.jpg", result.Data.Images[1].ImagePath);
        Assert.Equal("image3.jpg", result.Data.Images[2].ImagePath);

        Assert.Equal(1, result.Data.Images[0].DisplayOrder);
        Assert.Equal(1, result.Data.Images[1].DisplayOrder);
        Assert.Equal(2, result.Data.Images[2].DisplayOrder);
    }
}
