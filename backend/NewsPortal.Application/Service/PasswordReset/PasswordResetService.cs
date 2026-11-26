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
    private readonly IUserRepository _userRepository;
    private readonly IPasswordResetTokenRepository _tokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;

    public PasswordResetService(
        IUserRepository userRepository,
        IPasswordResetTokenRepository tokenRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        IRefreshTokenRepository refreshTokenRepository)
    {
        _userRepository = userRepository;
        _tokenRepository = tokenRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _refreshTokenRepository = refreshTokenRepository;
    }

    public async Task<ApiResponse<bool>> ForgotPasswordAsync(
        ForgotPasswordDto dto)
    {
        var user =
            await _userRepository.GetByEmailAsync(dto.Email);

        if (user is null)
        {
            return ApiResponse<bool>.Success(
                true,
                "اگر ایمیل ثبت شده باشد، لینک بازیابی ارسال خواهد شد.");
        }

        // Invalidate previous valid reset tokens.
        await _tokenRepository.RevokeAllValidForUserAsync(user.Id);

        // Keep the raw token for the email.
        var token = TokenHasher.GenerateToken();
        var expiresAt = DateTime.UtcNow.AddHours(1);

        // Store only the hash in the database.
        var resetToken = new PasswordResetToken(
            user.Id,
            TokenHasher.Hash(token),
            expiresAt);

        await _tokenRepository.AddAsync(resetToken);
        await _unitOfWork.CommitAsync();

        await _emailService.SendPasswordResetEmailAsync(
            user.Email,
            token);

        return ApiResponse<bool>.Success(
            true,
            "اگر ایمیل ثبت شده باشد، لینک بازیابی ارسال خواهد شد.");
    }

    public async Task<ApiResponse<bool>> ResetPasswordAsync(
        ResetPasswordDto dto)
    {
        // Repository hashes the received token before lookup.
        var resetToken =
            await _tokenRepository.GetValidTokenAsync(dto.Token);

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

        // Revoke all active refresh sessions after password reset.
        await _refreshTokenRepository.RevokeAllActiveForUserAsync(
            user.Id);

        await _unitOfWork.CommitAsync();

        return ApiResponse<bool>.Success(
            true,
            "رمز عبور با موفقیت تغییر کرد.");
    }
}