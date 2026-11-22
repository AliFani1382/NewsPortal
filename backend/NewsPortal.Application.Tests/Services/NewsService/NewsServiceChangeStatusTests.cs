using Xunit;
using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Application.DTOs.News;
using NewsPortal.Application.Tests.Services;
using NewsPortal.Domain.Enums;
using NewsEntity = NewsPortal.Domain.Entities.News;


namespace NewsPortal.Application.Tests.Services.News
{
    public class NewsServiceChangeStatusTests : NewsServiceTestBase
    {
        [Fact]
        public async Task ChangeStatusAsync_WhenNewsDoesNotExist_ReturnsNotFound()
        {
            int newsId = 100;

            var dto = new ChangeNewsStatusDto
            {
                Status = NewsStatus.Published
            };

            _newsRepository
                .Setup(repository => repository.GetByIdAsync(newsId))
                .ReturnsAsync((NewsEntity?)null);

            //Act
            var result = await _sut.ChangeStatusAsync(
                newsId,
                dto);


            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

            _unitOfWork.Verify(
                unitofwork => unitofwork.CommitAsync(),
                Times.Never);

            _notificationService.Verify(
                notification => notification.CreateAsync(
                    It.IsAny<int>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);
        }
        [Fact]
        public async Task ChangeStatusAsync_WhenStatusChangesToPublished_SendsNotificationToWriter()
        {
            // Arrange
            int newsId = 100;
            int writerId = 10;

            var news = new NewsEntity
            {
                Id = newsId,
                Title = "Test News",
                Slug = "test-news",
                Content = "Test Content",
                WriterId = writerId,
                Status = NewsStatus.PendingReview
            };
            var dto = new ChangeNewsStatusDto
            {
                Status = NewsStatus.Published
            };

            _newsRepository
       .Setup(repository => repository.GetByIdAsync(newsId))
       .ReturnsAsync(news);

            // Act
            var result = await _sut.ChangeStatusAsync(
                newsId,
                dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Equal(
                NewsStatus.Published.ToString(),
                result.Data.Status);

            _unitOfWork.Verify(
                unitofwork => unitofwork.CommitAsync(),
                Times.Once);

            _notificationService.Verify(
        notification => notification.CreateAsync(
            writerId,
            "خبر شما منتشر شد",
            "خبر «Test News» با موفقیت منتشر شد.",
            "/news/test-news"),
        Times.Once);
        }
        [Fact]
        public async Task ChangeStatusAsync_WhenStatusChangesToRejected_SendsNotificationToWriter()
        {
            // Arrange
            int newsId = 100;
            int writerId = 10;

            var news = new NewsEntity
            {
                Id = newsId,
                Title = "Test News",
                Slug = "test-news",
                Content = "Test Content",
                WriterId = writerId,
                Status = NewsStatus.PendingReview
            };

            var dto = new ChangeNewsStatusDto
            {
                Status = NewsStatus.Rejected
            };

            _newsRepository
                .Setup(repository => repository.GetByIdAsync(newsId))
                .ReturnsAsync(news);

            // Act
            var result = await _sut.ChangeStatusAsync(
                newsId,
                dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            Assert.Equal(
                NewsStatus.Rejected.ToString(),
                result.Data.Status);

            _unitOfWork.Verify(
                u => u.CommitAsync(),
                Times.Once);

            _notificationService.Verify(
                n => n.CreateAsync(
                    writerId,
                    "خبر شما رد شد",
                    "خبر «Test News» توسط مدیر رد شد.",
                    "/news/test-news"),
                Times.Once);
        }
        [Fact]
        public async Task ChangeStatusAsync_WhenStatusChangesToDraft_DoesNotSendNotification()
        {
            // Arrange
            int newsId = 100;

            var news = new NewsEntity
            {
                Id = newsId,
                Title = "Test News",
                Slug = "test-news",
                Content = "Test Content",
                WriterId = 10,
                Status = NewsStatus.PendingReview
            };

            var dto = new ChangeNewsStatusDto
            {
                Status = NewsStatus.Draft
            };

            _newsRepository
                .Setup(repository => repository.GetByIdAsync(newsId))
                .ReturnsAsync(news);

            // Act
            var result = await _sut.ChangeStatusAsync(
                newsId,
                dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            Assert.Equal(
                NewsStatus.Draft.ToString(),
                result.Data.Status);

            _unitOfWork.Verify(
                u => u.CommitAsync(),
                Times.Once);

            _notificationService.Verify(
                n => n.CreateAsync(
                    It.IsAny<int>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        [Fact]
        public async Task ChangeStatusAsync_WhenStatusDoesNotChange_DoesNotSendNotification()
        {
            // Arrange
            int newsId = 100;

            var news = new NewsEntity
            {
                Id = newsId,
                Title = "Test News",
                Slug = "test-news",
                Content = "Test Content",
                WriterId = 10,
                Status = NewsStatus.Published
            };

            var dto = new ChangeNewsStatusDto
            {
                Status = NewsStatus.Published
            };

            _newsRepository
                .Setup(repository => repository.GetByIdAsync(newsId))
                .ReturnsAsync(news);

            // Act
            var result = await _sut.ChangeStatusAsync(
                newsId,
                dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            Assert.Equal(
                NewsStatus.Published.ToString(),
                result.Data.Status);

            _unitOfWork.Verify(
                u => u.CommitAsync(),
                Times.Once);

            _notificationService.Verify(
                n => n.CreateAsync(
                    It.IsAny<int>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);
        }





    }


    }

    

