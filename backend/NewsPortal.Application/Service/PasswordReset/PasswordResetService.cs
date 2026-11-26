using Microsoft.Extensions.Logging;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Common.Security;
using NewsPortal.Application.DTOs.PasswordReset;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Domain.Entities;

namespace NewsPortal.Application.Service.PasswordReset;

public sealed class PasswordResetService : IPasswordResetService
{
    private const string GenericForgotMessage =
        "اگر ایمیل ثبت شده باشد، لینک بازیابی ارسال خواهد شد.";

    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _tokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ILogger<PasswordResetService> _logger;

    public PasswordResetService(
        IUserRepository userRepository,
        IPasswordResetTokenRepository tokenRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        IRefreshTokenRepository refreshTokenRepository,
        ILogger<PasswordResetService> logger)
    {
        _userRepository = userRepository;
        _tokenRepository = tokenRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _refreshTokenRepository = refreshTokenRepository;
        _logger = logger;
    }

    public async Task<ApiResponse<bool>> ForgotPasswordAsync(
        ForgotPasswordDto dto)
    {
        var user = await _userRepository.GetByEmailAsync(dto.Email);

        if (user is null)
        {
            return ApiResponse<bool>.Success(
                true,
                GenericForgotMessage);
        }

        // A new request invalidates the links that were sent earlier.
        var previousTokens =
            await _tokenRepository.GetValidTokensByUserIdAsync(user.Id);

        foreach (var previousToken in previousTokens)
        {
            previousToken.MarkAsUsed();
        }

        var rawToken = TokenHasher.GenerateToken();

        var resetToken = new PasswordResetToken(
            user.Id,
            TokenHasher.Hash(rawToken),
            DateTime.UtcNow.AddHours(1));

        await _tokenRepository.AddAsync(resetToken);
        await _unitOfWork.CommitAsync();

        try
        {
            await _emailService.SendPasswordResetEmailAsync(
                user.Email,
                rawToken);
        }
        catch (Exception ex)
        {
            // Identical response for known and unknown addresses, even when
            // the mail server is down.
            _logger.LogError(
                ex,
                "Failed to send the password reset e-mail.");
        }

        return ApiResponse<bool>.Success(
            true,
            GenericForgotMessage);
    }

    public async Task<ApiResponse<bool>> ResetPasswordAsync(
        ResetPasswordDto dto)
    {
        var resetToken =
            await _tokenRepository.GetValidTokenAsync(
                TokenHasher.Hash(dto.Token));

        if (resetToken is null)
        {
            return ApiResponse<bool>.Failure(
                ApiErrorCode.ValidationError,
                "توکن بازیابی نامعتبر یا منقضی شده است.");
        }

        var user =
            await _userRepository.GetByIdAsync(resetToken.UserId);

        if (user is null)
        {
            return ApiResponse<bool>.Failure(
                ApiErrorCode.NotFound,
                "کاربر مورد نظر پیدا نشد.");
        }

        var passwordHash =
            _passwordHasher.Hash(dto.NewPassword);

        user.ChangePassword(passwordHash);

        resetToken.MarkAsUsed();

        // Every existing session must end after a password reset.
        await _refreshTokenRepository.RevokeAllActiveForUserAsync(user.Id);

        await _unitOfWork.CommitAsync();

        return ApiResponse<bool>.Success(
            true,
            "رمز عبور با موفقیت تغییر کرد.");
    }
}
