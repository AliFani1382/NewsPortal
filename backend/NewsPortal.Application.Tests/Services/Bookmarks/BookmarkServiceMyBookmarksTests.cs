using Moq;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Application.Service.Bookmarks;
using NewsPortal.Domain.Entities;
using NewsPortal.Domain.Enums;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services.Bookmarks;

public class BookmarkServiceMyBookmarksTests
{
    private readonly Mock<IBookmarkRepository> _bookmarkRepository = new();
    private readonly Mock<INewsRepository> _newsRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly BookmarkService _sut;

    public BookmarkServiceMyBookmarksTests()
    {
        _sut = new BookmarkService(
            _bookmarkRepository.Object,
            _newsRepository.Object,
            _unitOfWork.Object);
    }

    private static Bookmark CreateBookmark(int newsId, NewsStatus status, string content)
    {
        var bookmark = new Bookmark(newsId, 5);

        var news = new NewsEntity
        {
            Id = newsId,
            Title = $"News {newsId}",
            Slug = $"news-{newsId}",
            Content = content,
            WriterId = 10,
            Status = status
        };

        typeof(Bookmark).GetProperty("News")!.SetValue(bookmark, news);

        return bookmark;
    }

    [Fact]
    public async Task GetMyBookmarksAsync_ReturnsOnlyPublishedNews_WithSummaryContent()
    {
        IReadOnlyList<Bookmark> bookmarks = new List<Bookmark>
        {
            CreateBookmark(1, NewsStatus.Published, new string('a', 500)),
            CreateBookmark(2, NewsStatus.Draft, "secret draft"),
            CreateBookmark(3, NewsStatus.PendingReview, "secret pending")
        };

        _bookmarkRepository
            .Setup(r => r.GetByUserIdAsync(5))
            .ReturnsAsync(bookmarks);

        var result = await _sut.GetMyBookmarksAsync(5);

        Assert.True(result.IsSuccess);
        var single = Assert.Single(result.Data!);
        Assert.Equal(1, single.Id);
        Assert.True(single.Content.Length < 500);
    }
}
