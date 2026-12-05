using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Application.Service.Bookmarks;
using NewsPortal.Domain.Entities;
using NewsPortal.Domain.Enums;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services.Bookmarks;

public class BookmarkServiceTests
{
    private readonly Mock<IBookmarkRepository> _bookmarkRepository = new();
    private readonly Mock<INewsRepository> _newsRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly BookmarkService _sut;

    public BookmarkServiceTests()
    {
        _sut = new BookmarkService(
            _bookmarkRepository.Object,
            _newsRepository.Object,
            _unitOfWork.Object);
    }

    private static NewsEntity CreateNews(NewsStatus status) => new()
    {
        Id = 1,
        Title = "Title",
        Slug = "title",
        Content = "Content",
        WriterId = 10,
        Status = status
    };

    [Theory]
    [InlineData(NewsStatus.Draft)]
    [InlineData(NewsStatus.PendingReview)]
    [InlineData(NewsStatus.Rejected)]
    public async Task AddAsync_WhenNewsIsNotPublished_ReturnsNotFound(NewsStatus status)
    {
        _newsRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(CreateNews(status));

        var result = await _sut.AddAsync(1, 5);

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);
        _bookmarkRepository.Verify(r => r.AddAsync(It.IsAny<Bookmark>()), Times.Never);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task AddAsync_WhenNewsDoesNotExist_ReturnsNotFound()
    {
        _newsRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync((NewsEntity?)null);

        var result = await _sut.AddAsync(1, 5);

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);
    }

    [Fact]
    public async Task AddAsync_WhenNewsIsPublished_AddsBookmarkAndCommits()
    {
        _newsRepository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(CreateNews(NewsStatus.Published));
        _bookmarkRepository.Setup(r => r.GetByUserAndNewsAsync(5, 1))
            .ReturnsAsync((Bookmark?)null);

        var result = await _sut.AddAsync(1, 5);

        Assert.True(result.IsSuccess);
        _bookmarkRepository.Verify(r => r.AddAsync(It.IsAny<Bookmark>()), Times.Once);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Fact]
    public async Task GetStatusAsync_WhenNewsIsNotPublished_ReturnsNotFound()
    {
        _newsRepository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(CreateNews(NewsStatus.Draft));

        var result = await _sut.GetStatusAsync(1, 5);

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);
    }
}
