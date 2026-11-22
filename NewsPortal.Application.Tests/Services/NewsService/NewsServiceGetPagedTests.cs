using Moq;
using NewsPortal.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services.News
{
    public class NewsServiceGetPagedTests : NewsServiceTestBase
    {
        [Fact]
        public async Task GetPagedAsync_WhenPageNumberIsLessThanOne_UsesDefaultPageNumber()
        {
            //Arrange
            const int pageNumber = 0;
            const int pagesize = 10;

            IReadOnlyList<NewsEntity> emptynews = new List<NewsEntity>();

            _newsRepository
                .Setup(repository => repository.GetPagedNewsAsync(
                    1,
                    pagesize,
                    null,
                    null,
                    null,
                    NewsStatus.Published))
                .ReturnsAsync((emptynews, 0));

            //Act
            var result = await _sut.GetPagedAsync(
                pageNumber,
                pagesize,
                null,
                null,
                null,
                false);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            _newsRepository.Verify(
                repository => repository.GetPagedNewsAsync(
                    1,
                    pagesize,
                    null,
                    null,
                    null,
                    NewsStatus.Published),
                Times.Once);
        }
        [Fact]
        public async Task GetPagedAsync_WhenPageSizeIsLessThanOne_UsesDefaultPageNumber()
        {
            //Arrange
            const int pageNumber = 1;
            const int pagesize = 0;

            IReadOnlyList<NewsEntity> emptynews = new List<NewsEntity>();

            _newsRepository
                .Setup(repository => repository.GetPagedNewsAsync(
                    1,
                   10,
                    null,
                    null,
                    null,
                    NewsStatus.Published))
                .ReturnsAsync((emptynews, 0));

            //Act
            var result = await _sut.GetPagedAsync(
                pageNumber,
                pagesize,
                null,
                null,
                null,
                false);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            _newsRepository.Verify(
                repository => repository.GetPagedNewsAsync(
                    pageNumber,
                    10,
                    null,
                    null,
                    null,
                    NewsStatus.Published),
                Times.Once);
        }
        [Fact]
        public async Task GetPagedAsync_WhenPageSizeIsGreaterThanOneHundred_UsesMaximumPageSize()
        {
            //Arrange
            const int pageNumber = 1;
            const int pagesize = 150;

            IReadOnlyList<NewsEntity> emptynews = new List<NewsEntity>();

            _newsRepository
                .Setup(repository => repository.GetPagedNewsAsync(
                   pageNumber,
                    100,
                    null,
                    null,
                    null,
                    NewsStatus.Published))
                .ReturnsAsync((emptynews, 0));

            //Act
            var result = await _sut.GetPagedAsync(
                pageNumber,
                pagesize,
                null,
                null,
                null,
                false);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            _newsRepository.Verify(
                repository => repository.GetPagedNewsAsync(
                    pageNumber,
                    100,
                    null,
                    null,
                    null,
                    NewsStatus.Published),
                Times.Once);
        }
        [Fact]
        public async Task GetPagedAsync_WhenUserIsNotAdmin_FilterPublishedNews()
        {
            //Arrange
            const int pagenumber = 1;
            const int pagesize = 10;

            IReadOnlyList<NewsEntity> newsempty = new List<NewsEntity>();

            _newsRepository
                .Setup(repository => repository.GetPagedNewsAsync(
                   pagenumber,
                   pagesize,
                   null,
                   null,
                   null,
                   NewsStatus.Published))
                .ReturnsAsync((newsempty, 0));

            //Act
            var result = await _sut.GetPagedAsync(
                pagenumber,
                pagesize,
                null,
                null,
                null,
                false);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            _newsRepository.Verify(
                repository => repository.GetPagedNewsAsync(
                    pagenumber,
                    pagesize,
                    null,
                    null,
                    null,
                    NewsStatus.Published),
                Times.Once);
        
        }
        [Fact]
        public async Task GetPagedAsync_WhenUserIsAdmin_DoesNotApplyStatusFilter()
        {
            //Arrange
            const int pagenumber = 1;
            const int pagesize = 10;

            IReadOnlyList<NewsEntity> newsempty = new List<NewsEntity>();

            _newsRepository
                .Setup(repository => repository.GetPagedNewsAsync(
                   pagenumber,
                   pagesize,
                   null,
                   null,
                   null,
                   null))
                .ReturnsAsync((newsempty, 0));

            //Act
            var result = await _sut.GetPagedAsync(
                pagenumber,
                pagesize,
                null,
                null,
                null,
                true);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            _newsRepository.Verify(
                repository => repository.GetPagedNewsAsync(
                    pagenumber,
                    pagesize,
                    null,
                    null,
                    null,
                   null),
                Times.Once);
        }
        [Fact]
        public async Task GetPagedNumber_WhenFilterAreProvider_PassesFiltersToRepository()
        {
            //Arrange
            const int pagenumber = 1;
            const int pagesize = 10;
            const int categoryId = 5;
            const int cityId = 10;
            const string search = "Technology";

            IReadOnlyList<NewsEntity> emptynews = new List<NewsEntity>();

            _newsRepository
                .Setup(
                repository => repository.GetPagedNewsAsync(
                    pagenumber,
                    pagesize,
                    categoryId,
                    cityId,
                    search,
                    NewsStatus.Published))
                .ReturnsAsync((emptynews, 0));

            //Act
            var result = await _sut.GetPagedAsync(
                pagenumber,
                pagesize,
                categoryId,
                cityId,
                search,
                false);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);

            _newsRepository.Verify(
                repository => repository.GetPagedNewsAsync(
                    pagenumber,
                    pagesize,
                    categoryId,
                    cityId,
                    search,
                    NewsStatus.Published),
                Times.Once);
        }

        [Fact]
        public async Task GetPagedAsync_WhenNewsExists_ReturnsMappedNewsDtos()
        {
            //Arrange
            const int pageNumber = 1;
            const int pageSize = 10;

            var news = new NewsEntity
            {
                Id = 1,
                Title = "Test News",
                Slug = "test_news",
                Content = "This is test news content",
                WriterId = 10,
                Status = NewsStatus.Published
            };

            IReadOnlyList<NewsEntity> newsList = new List<NewsEntity>
            {
                news
            };

            const int totalCount = 1;

            _newsRepository
                .Setup(repository => repository.GetPagedNewsAsync(
                    pageNumber,
                    pageSize,
                    null,
                    null,
                    null,
                    NewsStatus.Published))
                .ReturnsAsync((newsList, totalCount));

            //Act
            var result = await _sut.GetPagedAsync(
                pageNumber,
                pageSize,
                null,
                null,
                null,
                false);

            //Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Data);
            Assert.Single(result.Data.Items);
            Assert.Equal(news.Title, result.Data.Items[0].Title);
            Assert.Equal(news.Slug, result.Data.Items[0].Slug);
            Assert.Equal(totalCount, result.Data.TotalCount);
        }

    }
}

