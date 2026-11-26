using Microsoft.Extensions.Logging;
using Moq;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Common.Security;
using NewsPortal.Application.DTOs.Newsletter;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Application.Service.Newsletter;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Application.Tests.Services.Newsletter;

public class NewsletterServiceTests
{
    private readonly Mock<INewsletterSubscriberRepository> _repository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IEmailService> _emailService = new();
    private readonly Mock<ILogger<NewsletterService>> _logger = new();
    private readonly NewsletterService _sut;

    public NewsletterServiceTests()
    {
        _sut = new NewsletterService(
            _repository.Object,
            _unitOfWork.Object,
            _emailService.Object,
            _logger.Object);
    }

    [Fact]
    public async Task SubscribeAsync_ForNewEmail_CreatesInactiveSubscriberAndSendsConfirmation()
    {
        _repository.Setup(r => r.GetByEmailAsync("a@b.com"))
            .ReturnsAsync((NewsletterSubscriber?)null);

        NewsletterSubscriber? added = null;
        _repository.Setup(r => r.AddAsync(It.IsAny<NewsletterSubscriber>()))
            .Callback<NewsletterSubscriber>(s => added = s)
            .Returns(Task.CompletedTask);

        var result = await _sut.SubscribeAsync(
            new SubscribeNewsletterDto { Email = "  A@B.com " });

        Assert.True(result.IsSuccess);
        Assert.NotNull(added);
        Assert.False(added!.IsActive);
        Assert.Equal("a@b.com", added.Email);
        _emailService.Verify(
            e => e.SendNewsletterConfirmationEmailAsync("a@b.com", It.IsAny<string>()),
            Times.Once);
    }

    [Fact]
    public async Task SubscribeAsync_WhenAlreadyActive_DoesNotSendEmail_AndReturnsSameMessage()
    {
        var active = new NewsletterSubscriber(
            "a@b.com", "hash", DateTime.UtcNow.AddHours(1), "unsub");
        active.ConfirmSubscription("unsub2");

        _repository.Setup(r => r.GetByEmailAsync("a@b.com")).ReturnsAsync(active);

        var existing = await _sut.SubscribeAsync(
            new SubscribeNewsletterDto { Email = "a@b.com" });

        _repository.Setup(r => r.GetByEmailAsync("new@b.com"))
            .ReturnsAsync((NewsletterSubscriber?)null);
        var fresh = await _sut.SubscribeAsync(
            new SubscribeNewsletterDto { Email = "new@b.com" });

        Assert.Equal(fresh.Message, existing.Message);
        _emailService.Verify(
            e => e.SendNewsletterConfirmationEmailAsync("a@b.com", It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task SubscribeAsync_WhenConfirmationWasJustSent_IsThrottledPerEmail()
    {
        var pending = new NewsletterSubscriber(
            "a@b.com", "hash", DateTime.UtcNow.AddHours(24), "unsub");

        _repository.Setup(r => r.GetByEmailAsync("a@b.com")).ReturnsAsync(pending);

        await _sut.SubscribeAsync(new SubscribeNewsletterDto { Email = "a@b.com" });

        _emailService.Verify(
            e => e.SendNewsletterConfirmationEmailAsync(It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);
    }

    [Fact]
    public async Task ConfirmSubscriptionAsync_WithValidToken_ActivatesSubscriber()
    {
        var subscriber = new NewsletterSubscriber(
            "a@b.com", TokenHasher.Hash("raw"), DateTime.UtcNow.AddHours(1), "unsub");

        _repository.Setup(r => r.GetByConfirmationTokenAsync(TokenHasher.Hash("raw")))
            .ReturnsAsync(subscriber);

        await _sut.ConfirmSubscriptionAsync(
            new ConfirmNewsletterSubscriptionDto { Token = "raw" });

        Assert.True(subscriber.IsActive);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Once);
    }

    [Fact]
    public async Task ConfirmSubscriptionAsync_WithExpiredToken_DoesNothing()
    {
        var subscriber = new NewsletterSubscriber(
            "a@b.com", TokenHasher.Hash("raw"), DateTime.UtcNow.AddHours(-1), "unsub");

        _repository.Setup(r => r.GetByConfirmationTokenAsync(TokenHasher.Hash("raw")))
            .ReturnsAsync(subscriber);

        await _sut.ConfirmSubscriptionAsync(
            new ConfirmNewsletterSubscriptionDto { Token = "raw" });

        Assert.False(subscriber.IsActive);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Never);
    }

    [Fact]
    public async Task UnsubscribeAsync_WithValidToken_DeactivatesSubscriber()
    {
        var hash = TokenHasher.Hash("unsub-raw");
        var subscriber = new NewsletterSubscriber(
            "a@b.com", "c", DateTime.UtcNow.AddHours(1), hash);
        subscriber.ConfirmSubscription(hash);

        _repository.Setup(r => r.GetByUnsubscribeTokenAsync(hash)).ReturnsAsync(subscriber);

        await _sut.UnsubscribeAsync(new UnsubscribeNewsletterDto { Token = "unsub-raw" });

        Assert.False(subscriber.IsActive);
        _unitOfWork.Verify(u => u.CommitAsync(), Times.Once);
    }
}
