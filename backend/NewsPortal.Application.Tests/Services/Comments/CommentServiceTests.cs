using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.DTOs.Comments;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Application.Service.Comments;
using NewsPortal.Domain.Entities;
using NewsPortal.Domain.Enums;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services.Comments;

public class CommentServiceTests
{
    private readonly Mock<ICommentRepository> _commentRepository = new();
    private readonly Mock<INewsRepository> _newsRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<INotificationService> _notificationService = new();
    private readonly CommentService _sut;

    public CommentServiceTests()
    {
        _sut = new CommentService(
            _commentRepository.Object,
            _newsRepository.Object,
            _unitOfWork.Object,
            _notificationService.Object);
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
    public async Task CreateAsync_WhenNewsIsNotPublished_ReturnsNotFound(NewsStatus status)
    {
        _newsRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(CreateNews(status));

        var result = await _sut.CreateAsync(
            1,
            new CreateCommentDto { Content = "hello" },
            5);

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);
        _commentRepository.Verify(r => r.AddAsync(It.IsAny<Comment>()), Times.Never);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task GetByNewsIdAsync_WhenNotPublishedAndNotAdmin_ReturnsNotFound()
    {
        _newsRepository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(CreateNews(NewsStatus.Draft));

        var result = await _sut.GetByNewsIdAsync(1, isAdmin: false);

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);
    }

    [Fact]
    public async Task GetByNewsIdAsync_WhenNotPublishedButAdmin_ReturnsComments()
    {
        _newsRepository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(CreateNews(NewsStatus.Draft));
        _commentRepository.Setup(r => r.GetByNewsIdAsync(1, true))
            .ReturnsAsync(new List<Comment>());

        var result = await _sut.GetByNewsIdAsync(1, isAdmin: true);

        Assert.True(result.IsSuccess);
    }
}
