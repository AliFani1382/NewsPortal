using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services.News
{
    public class NewsServiceSetFeaturedTests : NewsServiceTestBase
    {
        [Fact]
        public async Task SetFeaturedAsync_WhenNewsDoesNotExist_ReturnsNotFound()
        {
            //Arrange
            const int newsId = 100;

            _newsRepository
                .Setup(repository => repository.GetByIdAsync(newsId))
                .ReturnsAsync((NewsEntity?)null);

            //Act
            var result = await _sut.SetFeaturedAsync(newsId, true);

            //Assert
            Assert.False(result.IsSuccess);

            _newsRepository.Verify(
                repository => repository.GetByIdAsync(newsId), Times.Once);
            _newsRepository.Verify(
                repository => repository.Update(It.IsAny<NewsEntity>()), Times.Never);
            _unitOfWork.Verify(
                unitofwork => unitofwork.CommitAsync(), Times.Never);
        }
        [Fact]
        public async Task SetFeaturedAsync_WhenNewsExistsAndIsFeaturedIsTrue_UpdatesNews()
        {
            //Arrange
            const int newsId = 100;

            var news = new NewsEntity
            {
                Id = newsId,
                Title = "Test News",
                Slug = "test-news",
                Content = "This is test news content",
                WriterId = 10,
                IsFeatured = false
            };

            _newsRepository
                .Setup(repository => repository.GetByIdAsync(newsId))
                .ReturnsAsync(news);

            //Act
            var result = await _sut.SetFeaturedAsync(newsId, true);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.True(news.IsFeatured);

            _newsRepository.Verify(
                repository => repository.Update(news),
                Times.Once);

            _unitOfWork.Verify(
                unitofwork => unitofwork.CommitAsync(),
                Times.Once);
        }
        [Fact]
        public async Task SetFeaturedAsync_WhenNewsExistsAndIsFeaturedIsFalse_UpdatesNews()
        {
            //Arrange
            const int newsId = 100;

            var news = new NewsEntity
            {
                Id = newsId,
                Title = "Test News",
                Slug = "test-news",
                Content = "This is test news content",
                WriterId = 10,
                IsFeatured = true
            };

            _newsRepository
                .Setup(repository => repository.GetByIdAsync(newsId))
                .ReturnsAsync(news);

            //Act
            var result = await _sut.SetFeaturedAsync(newsId, false);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.False(news.IsFeatured);

            _newsRepository.Verify(
                repository => repository.Update(news),
                Times.Once);

            _unitOfWork.Verify(
                unitofwork => unitofwork.CommitAsync(),
                Times.Once);
        }
    }
}
