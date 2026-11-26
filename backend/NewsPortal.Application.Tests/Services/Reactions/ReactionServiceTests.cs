using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Application.Service.Reactions;
using NewsPortal.Domain.Entities;
using NewsPortal.Domain.Enums;
using NewsEntity = NewsPortal.Domain.Entities.News;

namespace NewsPortal.Application.Tests.Services.Reactions;

public class ReactionServiceTests
{
    private readonly Mock<INewsReactionRepository> _reactionRepository = new();
    private readonly Mock<INewsRepository> _newsRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly ReactionService _sut;

    public ReactionServiceTests()
    {
        _sut = new ReactionService(
            _reactionRepository.Object,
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
    public async Task SetReactionAsync_WhenNewsIsNotPublished_ReturnsNotFound(NewsStatus status)
    {
        _newsRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(CreateNews(status));

        var result = await _sut.SetReactionAsync(1, 5, "Like");

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);
        _reactionRepository.Verify(r => r.AddAsync(It.IsAny<NewsReaction>()), Times.Never);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Theory]
    [InlineData(NewsStatus.Draft)]
    [InlineData(NewsStatus.PendingReview)]
    [InlineData(NewsStatus.Rejected)]
    public async Task GetReactionAsync_WhenNewsIsNotPublished_ReturnsNotFound(
        NewsStatus status)
    {
        _newsRepository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(CreateNews(status));

        var result = await _sut.GetReactionAsync(1, 5);

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.NotFound, result.ErrorCode);

        _reactionRepository.Verify(
            r => r.GetByUserAndNewsAsync(It.IsAny<int>(), It.IsAny<int>()),
            Times.Never);

        _reactionRepository.Verify(
            r => r.CountByNewsAndTypeAsync(
                It.IsAny<int>(),
                It.IsAny<ReactionType>()),
            Times.Never);
    }


    [Fact]
    public async Task SetReactionAsync_WhenTypeIsInvalid_ReturnsValidationError()
    {
        _newsRepository.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(CreateNews(NewsStatus.Published));

        var result = await _sut.SetReactionAsync(1, 5, "Love");

        Assert.False(result.IsSuccess);
        Assert.Equal(ApiErrorCode.ValidationError, result.ErrorCode);
    }
}
