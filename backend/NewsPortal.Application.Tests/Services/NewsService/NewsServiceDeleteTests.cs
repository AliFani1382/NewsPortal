using Xunit;
using Moq;
using NewsPortal.Application.Tests.Services;
using NewsPortal.Domain.Enums;
using NewsPortal.Application.Common;
using NewsEntity = NewsPortal.Domain.Entities.News;
using Microsoft.Extensions.Configuration.UserSecrets;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Application.Tests.Services.News;

public class NewsServiceDeleteTests : NewsServiceTestBase
{
    [Fact]
    public async Task DeleteAsync_WhenNewsDoesNotExist_ReturnsNotFound()
    {
        //Arrangr
        int newsId = 100;

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync((NewsEntity?)null);

        //Act
        var result = await _sut.DeleteAsync(
            newsId,
            userId: 10,
            isAdmin: false);

        //Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

        _newsRepository.Verify(
            repository => repository.Remove(It.IsAny<NewsEntity>()),
            Times.Never);
        _unitOfWork.Verify(
        u => u.CommitAsync(),
        Times.Never);

        _fileService.Verify(
            f => f.DeleteFileAsync(It.IsAny<string>()),
            Times.Never);

         }
    [Fact]
    public async Task DeleteAsync_WhenUserIsNotOwnerAndNotAdmin_ReturnsForbidden()
    {
        //Arrange
        int newsId = 100;
        int userId = 10;

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Slug = "test-news",
            Content = " Test Content",
            WriterId = 20
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        //Act
        var result = await _sut.DeleteAsync(
            newsId,
            userId,
            isAdmin: false);

        //Assert
        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.Forbidden, result.ErrorCode);

        _newsRepository.Verify(
            repository => repository.Remove(It.IsAny<NewsEntity>()),
            Times.Never);
        _unitOfWork.Verify(
            unitofwork => unitofwork.CommitAsync(),
            Times.Never);
        _fileService.Verify(
            fileservice => fileservice.DeleteFileAsync(It.IsAny<string>()),
            Times.Never);
    }
    [Fact] 
    public async Task DeleteAsync_WhenUserIsOwner_DeletesNewsSuccessfully()
    {
        // Arrange
        int newsId = 100;
        int userId = 10;

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Slug = "test-news",
            Content = "Test Content",
            WriterId = userId
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        //Act
        var result = await _sut.DeleteAsync(
            newsId,
            userId,
            isAdmin: false);

        //Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);

        _newsRepository.Verify(
            repository => repository.Remove(news),
            Times.Once);

        _unitOfWork.Verify(
            unitofwork => unitofwork.CommitAsync(),
            Times.Once);

        _fileService.Verify(
            fileservice => fileservice.DeleteFileAsync(It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WhenAdminDeletesNews_DeletesNewsSuccessfully()
    {
        // Arrange
        int newsId = 100;
        int adminId = 10;

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Slug = "test-news",
            Content = "Test Content",
            WriterId = 20
        };
        _newsRepository
        .Setup(repository => repository.GetByIdAsync(newsId))
        .ReturnsAsync(news);

        // Act
        var result = await _sut.DeleteAsync(
            newsId,
            adminId,
            isAdmin: true);


        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);

        _newsRepository.Verify(
            repository => repository.Remove(news),
            Times.Once);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Once);

        _fileService.Verify(
            f => f.DeleteFileAsync(It.IsAny<string>()),
            Times.Never);
    }
    [Fact]
    public async Task DeleteAsync_WhenNewsHasImages_DeletesImageFiles()
    {
        // Arrange
        int newsId = 100;
        int userId = 10;

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Slug = "test-news",
            Content = "Test Content",
            WriterId = userId,
            NewsImages =
[
    new NewsImage(0, "images/news/image1.jpg", 0),
    new NewsImage(0, "images/news/image2.jpg", 1)
]
        };
        _newsRepository
            .Setup(repossitory => repossitory.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        //Act
        var result = await _sut.DeleteAsync(
            newsId,
            userId,
            isAdmin: false);

        //Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);


        _newsRepository.Verify(
            repository => repository.Remove(news),
            Times.Once);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Once);

        _fileService.Verify(
            f => f.DeleteFileAsync("images/news/image1.jpg"),
            Times.Once);

        _fileService.Verify(
            f => f.DeleteFileAsync("images/news/image2.jpg"),
            Times.Once);
    }
    [Fact]
    public async Task DeleteAsync_WhenNewsHasNoImages_DeletesNewsSuccessfully()
    {
        // Arrange
        int newsId = 100;
        int userId = 10;

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Slug = "test-news",
            Content = "Test Content",
            WriterId = userId
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        // Act
        var result = await _sut.DeleteAsync(
            newsId,
            userId,
            isAdmin: false);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);

        _newsRepository.Verify(
            repository => repository.Remove(news),
            Times.Once);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Once);

        _fileService.Verify(
            f => f.DeleteFileAsync(It.IsAny<string>()),
            Times.Never);
    }
    [Fact]
    public async Task DeleteAsync_WhenImagePathIsEmpty_DoesNotDeleteFile()
    {
        // Arrange
        int newsId = 100;
        int userId = 10;

        var news = new NewsEntity
        {
            Id = newsId,
            Title = "Test News",
            Slug = "test-news",
            Content = "Test Content",
            WriterId = userId,
            NewsImages =
            [
                new NewsImage(0, "", 0)
            ]
        };

        _newsRepository
            .Setup(repository => repository.GetByIdAsync(newsId))
            .ReturnsAsync(news);

        // Act
        var result = await _sut.DeleteAsync(
            newsId,
            userId,
            isAdmin: false);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Data);

        _newsRepository.Verify(
            repository => repository.Remove(news),
            Times.Once);

        _unitOfWork.Verify(
            u => u.CommitAsync(),
            Times.Once);

        _fileService.Verify(
            f => f.DeleteFileAsync(It.IsAny<string>()),
            Times.Never);
    }


}


 