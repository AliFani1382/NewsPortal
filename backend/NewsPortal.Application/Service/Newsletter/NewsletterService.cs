
using Microsoft.Extensions.Logging;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.DTOs.Newsletter;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using System.Security.Cryptography;
using NewsPortal.Application.Common.Security;
namespace NewsPortal.Application.Service.Newsletter;

public sealed class NewsletterService : INewsletterService
{
    private readonly INewsletterSubscriberRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly ILogger<NewsletterService> _logger;

    private const string GenericMessage =
        "اگر درخواست شما معتبر باشد، نتیجه آن از طریق ایمیل اطلاع‌رسانی خواهد شد.";

    public NewsletterService(
        INewsletterSubscriberRepository repository,
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        ILogger<NewsletterService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<ApiResponse<bool>> SubscribeAsync(
        SubscribeNewsletterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var subscriber =
            await _repository.GetByEmailAsync(email);

        if (subscriber?.IsActive == true)
        {
            return ApiResponse<bool>.Success(true, GenericMessage);
        }

        // Per-email throttle (the IP rate limit alone cannot stop someone from
        // flooding one victim's inbox): the confirmation token lives 24h, so a
        // token that expires in more than 23h55m was issued in the last 5 minutes.
        if (subscriber?.ConfirmationTokenExpiresAt is { } lastExpiry &&
            lastExpiry > DateTime.UtcNow.AddHours(24).AddMinutes(-5))
        {
            return ApiResponse<bool>.Success(true, GenericMessage);
        }

        var confirmationToken = GenerateToken();
        var unsubscribeToken = GenerateToken();

        var confirmationTokenHash =
            TokenHasher.Hash(confirmationToken);

        var unsubscribeTokenHash =
          TokenHasher.Hash(unsubscribeToken);

        var expiresAt = DateTime.UtcNow.AddHours(24);

        if (subscriber is null)
        {
            subscriber =
                new NewsPortal.Domain.Entities.NewsletterSubscriber(
                    email,
                    confirmationTokenHash,
                    expiresAt,
                    unsubscribeTokenHash);

            await _repository.AddAsync(subscriber);
        }
        else
        {
            subscriber.ReplaceConfirmationToken(
                confirmationTokenHash,
                expiresAt,
                unsubscribeTokenHash);
        }

        await _unitOfWork.CommitAsync();

        await TrySendConfirmationEmailAsync(
            email,
            confirmationToken);

        return ApiResponse<bool>.Success(true, GenericMessage);
    }

    public async Task<ApiResponse<bool>> ConfirmSubscriptionAsync(
        ConfirmNewsletterSubscriptionDto dto)
    {
        var tokenHash = TokenHasher.Hash(dto.Token);

        var subscriber =
            await _repository.GetByConfirmationTokenAsync(tokenHash);

        if (subscriber is null ||
            !subscriber.HasValidConfirmationToken())
        {
            return ApiResponse<bool>.Success(true, GenericMessage);
        }

        var unsubscribeToken = GenerateToken();

        subscriber.ConfirmSubscription(
            TokenHasher.Hash(unsubscribeToken));

        await _unitOfWork.CommitAsync();

        await TrySendUnsubscribeEmailAsync(
            subscriber.Email,
            unsubscribeToken);

        return ApiResponse<bool>.Success(true, GenericMessage);
    }

    public async Task<ApiResponse<bool>> UnsubscribeAsync(
        UnsubscribeNewsletterDto dto)
    {
        var tokenHash = TokenHasher.Hash(dto.Token);

        var subscriber =
            await _repository.GetByUnsubscribeTokenAsync(tokenHash);

        if (subscriber is null ||
            !subscriber.HasValidUnsubscribeToken(tokenHash))
        {
            return ApiResponse<bool>.Success(true, GenericMessage);
        }

        subscriber.Unsubscribe();

        await _unitOfWork.CommitAsync();

        return ApiResponse<bool>.Success(true, GenericMessage);
    }

    private static string GenerateToken()
    {
        return Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(32));
    }

    private async Task TrySendConfirmationEmailAsync(
        string email,
        string rawToken)
    {
        try
        {
            await _emailService.SendNewsletterConfirmationEmailAsync(
                email,
                rawToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send newsletter confirmation email.");
        }
    }

    private async Task TrySendUnsubscribeEmailAsync(
        string email,
        string rawToken)
    {
        try
        {
            await _emailService.SendNewsletterUnsubscribeEmailAsync(
                email,
                rawToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send newsletter unsubscribe email.");
        }
    }
}
