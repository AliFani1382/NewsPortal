using Microsoft.Extensions.Logging;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Common.Security;
using NewsPortal.Application.DTOs.EmailVerification;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;

namespace NewsPortal.Application.Service.EmailVerification;

public sealed class EmailVerificationService : IEmailVerificationService
{
    private const string GenericResendMessage =
        "اگر ایمیل ثبت شده باشد، لینک تأیید ارسال خواهد شد.";

    private readonly IUserRepository _userRepository;
    private readonly IEmailVerificationTokenRepository _tokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly ILogger<EmailVerificationService> _logger;

    public EmailVerificationService(
        IUserRepository userRepository,
        IEmailVerificationTokenRepository tokenRepository,
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        ILogger<EmailVerificationService> logger)
    {
        _userRepository = userRepository;
        _tokenRepository = tokenRepository;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<ApiResponse<VerifyEmailResponseDto>> VerifyEmailAsync(
        VerifyEmailDto dto)
    {
        var verificationToken =
            await _tokenRepository.GetValidTokenAsync(
                TokenHasher.Hash(dto.Token));

        if (verificationToken is null)
        {
            return ApiResponse<VerifyEmailResponseDto>.Failure(
                ApiErrorCode.ValidationError,
                "توکن تأیید ایمیل نامعتبر یا منقضی شده است.");
        }

        var user =
            await _userRepository.GetByIdAsync(
                verificationToken.UserId);

        if (user is null)
        {
            return ApiResponse<VerifyEmailResponseDto>.Failure(
                ApiErrorCode.NotFound,
                "کاربر مورد نظر پیدا نشد.");
        }

        user.VerifyEmail();

        verificationToken.MarkAsUsed();

        await _unitOfWork.CommitAsync();

        return ApiResponse<VerifyEmailResponseDto>.Success(
            new VerifyEmailResponseDto
            {
                IsVerified = true
            },
            "ایمیل با موفقیت تأیید شد.");
    }

    public async Task<ApiResponse<bool>> ResendVerificationAsync(
        ResendVerificationDto dto)
    {
        var user =
            await _userRepository.GetByEmailAsync(dto.Email);

        if (user is null || user.IsEmailVerified)
        {
            return ApiResponse<bool>.Success(
                true,
                GenericResendMessage);
        }

        var activeTokens =
            await _tokenRepository.GetValidTokensByUserIdAsync(user.Id);

        foreach (var token in activeTokens)
        {
            token.MarkAsUsed();
        }

        var rawToken = TokenHasher.GenerateToken();

        var newToken =
            new Domain.Entities.EmailVerificationToken(
                user.Id,
                TokenHasher.Hash(rawToken),
                DateTime.UtcNow.AddHours(24));

        await _tokenRepository.AddAsync(newToken);

        await _unitOfWork.CommitAsync();

        try
        {
            await _emailService.SendEmailVerificationEmailAsync(
                user.Email,
                rawToken);
        }
        catch (Exception ex)
        {
            // Same response either way, so the endpoint cannot be used to
            // find out which addresses are registered.
            _logger.LogError(
                ex,
                "Failed to send the verification e-mail.");
        }

        return ApiResponse<bool>.Success(
            true,
            GenericResendMessage);
    }
}
