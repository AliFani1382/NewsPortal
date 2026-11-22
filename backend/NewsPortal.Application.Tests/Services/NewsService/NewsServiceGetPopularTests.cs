using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services.News
{
    public class NewsServiceGetPopularTests : NewsServiceTestBase
    {
        [Fact]
        public async Task GetPoPularAsync_WhenCountIsLessThanOne_UsesdefaultCount()
        {
            //Arrange
            const int count = 0;

            IReadOnlyList<NewsEntity> emptyNews = new List<NewsEntity>();

            _newsRepository
                .Setup(repository => repository.GetPopularAsync(5))
                .ReturnsAsync(emptyNews);
            //Act
            var result = await _sut.GetPopularAsync(count);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            _newsRepository.Verify(
                repository => repository.GetPopularAsync(5),
                Times.Once);
        }
        [Fact]
        public async Task GetPopularAsync_WhenCountIsGreaterThanTwenty_UsesMaximumCount()
        {
            //Arrange
            const int count = 30;

            IReadOnlyList<NewsEntity> emptyNews = new List<NewsEntity>();

            _newsRepository
                .Setup(repository => repository.GetPopularAsync(20))
                .ReturnsAsync(emptyNews);
            //Act
            var result = await _sut.GetPopularAsync(count);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            _newsRepository.Verify(
                repository => repository.GetPopularAsync(20),
                Times.Once);
        }
        [Fact]
        public async Task GetPopularAsync_WhenCountIsValid_UsesRequestedCount()
        {
            //Arrange
            const int count = 10;

            IReadOnlyList<NewsEntity> emptyNews = new List<NewsEntity>();

            _newsRepository
                .Setup(repository => repository.GetPopularAsync(count))
                .ReturnsAsync(emptyNews);

            //Act
            var result = await _sut.GetPopularAsync(count);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            _newsRepository.Verify(
                repository => repository.GetPopularAsync(count),
                Times.Once);

        }
        [Fact]
        public async Task GetPopularAsync_WhenNoPopularNewsExist_ReturnsEmptyList()
        {
            //Arrange
            const int count = 5;
           
            IReadOnlyList<NewsEntity> emptyNews = new List<NewsEntity>();

            _newsRepository
                .Setup(repository => repository.GetPopularAsync(count))
                .ReturnsAsync(emptyNews);

            //Act
            var result = await _sut.GetPopularAsync(count);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data);
        }

    }
}
