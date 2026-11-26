using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Common.Security;
using NewsPortal.Application.DTOs.Auth;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using NewsPortal.Domain.Constants;
using NewsPortal.Domain.Entities;
using UserEntity = NewsPortal.Domain.Entities.User;

namespace NewsPortal.Application.Service.Auth;

public sealed class AuthService : IAuthService
{
    private const string InvalidCredentialsMessage =
        "نام کاربری یا رمز عبور اشتباه است.";

    private const string SessionExpiredMessage =
        "نشست شما منقضی شده است. لطفاً دوباره وارد شوید.";

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRoleRepository _roleRepository;
    private readonly IEmailVerificationTokenRepository _emailVerificationTokenRepository;
    private readonly IEmailService _emailService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService tokenService,
        IUnitOfWork unitOfWork,
        IRoleRepository roleRepository,
        IEmailVerificationTokenRepository emailVerificationTokenRepository,
        IEmailService emailService,
        IRefreshTokenRepository refreshTokenRepository,
        IConfiguration configuration,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
        _roleRepository = roleRepository;
        _emailVerificationTokenRepository = emailVerificationTokenRepository;
        _emailService = emailService;
        _refreshTokenRepository = refreshTokenRepository;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(
        RegisterDto dto)
    {
        var usernameExists =
            await _userRepository.ExistsByUsernameAsync(dto.Username);

        if (usernameExists)
        {
            return ApiResponse<AuthResponseDto>.Failure(
                ApiErrorCode.Conflict,
                "نام کاربری قبلاً استفاده شده است.");
        }

        var emailExists =
            await _userRepository.ExistsByEmailAsync(dto.Email);

        if (emailExists)
        {
            return ApiResponse<AuthResponseDto>.Failure(
                ApiErrorCode.Conflict,
                "ایمیل قبلاً استفاده شده است.");
        }

        var role =
            await _roleRepository.GetNameAsync(RoleNames.User);

        if (role is null)
        {
            return ApiResponse<AuthResponseDto>.Failure(
                ApiErrorCode.NotFound,
                "نقش کاربر پیدا نشد.");
        }

        var passwordHash =
            _passwordHasher.Hash(dto.Password);

        var user =
            new UserEntity(
                dto.Username,
                dto.Email,
                passwordHash,
                dto.FullName,
                role.Id);

        await _userRepository.AddAsync(user);

        await _unitOfWork.CommitAsync();

        var verificationToken = TokenHasher.GenerateToken();

        var emailVerificationToken =
            new EmailVerificationToken(
                user.Id,
                TokenHasher.Hash(verificationToken),
                DateTime.UtcNow.AddHours(24));

        await _emailVerificationTokenRepository.AddAsync(
            emailVerificationToken);

        await _unitOfWork.CommitAsync();

        // A mail-server problem must not turn a successful registration into
        // an error; the user can request the link again ("resend").
        try
        {
            await _emailService.SendEmailVerificationEmailAsync(
                user.Email,
                verificationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send the verification e-mail after registration.");
        }

        var token =
            _tokenService.GenerateToken(user);

        var refreshTokenValue = await IssueRefreshTokenAsync(user);
        await _unitOfWork.CommitAsync();

        var response =
            new AuthResponseDto
            {
                UserId = user.Id,
                Username = user.Username,
                Token = token,
                RefreshToken = refreshTokenValue,
                IsEmailVerified = user.IsEmailVerified
            };

        return ApiResponse<AuthResponseDto>.Success(response);
    }

    public async Task<ApiResponse<AuthResponseDto>> LoginAsync(
        LoginDto dto)
    {
        var user =
            await _userRepository.GetByUsernameOrEmailAsync(
                dto.UsernameOrEmail);

        if (user is null)
        {
            // Do the same amount of work as for a real user so that response
            // time does not reveal whether the account exists.
            _passwordHasher.Hash(dto.Password);

            return ApiResponse<AuthResponseDto>.Failure(
                ApiErrorCode.Unauthorized,
                InvalidCredentialsMessage);
        }

        var passwordValid =
            _passwordHasher.Verify(
                dto.Password,
                user.PasswordHash);

        if (!passwordValid)
        {
            return ApiResponse<AuthResponseDto>.Failure(
                ApiErrorCode.Unauthorized,
                InvalidCredentialsMessage);
        }

        // The account state is only revealed after a correct password.
        if (!user.IsActive)
        {
            return ApiResponse<AuthResponseDto>.Failure(
                ApiErrorCode.Forbidden,
                "حساب کاربری غیرفعال است.");
        }

        var token = _tokenService.GenerateToken(user);

        var refreshTokenValue = await IssueRefreshTokenAsync(user);
        await _unitOfWork.CommitAsync();

        var response = new AuthResponseDto
        {
            UserId = user.Id,
            Username = user.Username,
            Token = token,
            RefreshToken = refreshTokenValue,
            IsEmailVerified = user.IsEmailVerified
        };

        return ApiResponse<AuthResponseDto>.Success(response);
    }

    /// <summary>
    /// Creates a refresh token and returns the RAW value for the client.
    /// Only its SHA-256 hash is stored in the database.
    /// </summary>
    private async Task<string> IssueRefreshTokenAsync(UserEntity user)
    {
        var days = _configuration.GetValue<int?>("Jwt:RefreshTokenExpiryInDays") ?? 7;

        var rawValue = TokenHasher.GenerateToken(64);

        var refreshToken = new RefreshToken(
            user.Id,
            TokenHasher.Hash(rawValue),
            DateTime.UtcNow.AddDays(days));

        await _refreshTokenRepository.AddAsync(refreshToken);

        return rawValue;
    }

    public async Task<ApiResponse<AuthResponseDto>> RefreshTokenAsync(
        RefreshTokenRequestDto dto)
    {
        var storedToken =
            await _refreshTokenRepository.GetActiveTokenAsync(
                TokenHasher.Hash(dto.RefreshToken));

        if (storedToken is null)
        {
            return ApiResponse<AuthResponseDto>.Failure(
                ApiErrorCode.Unauthorized,
                SessionExpiredMessage);
        }

        var user = await _userRepository.GetByIdAsync(storedToken.UserId);

        if (user is null || !user.IsActive)
        {
            return ApiResponse<AuthResponseDto>.Failure(
                ApiErrorCode.Unauthorized,
                SessionExpiredMessage);
        }

        storedToken.Revoke();

        var newAccessToken = _tokenService.GenerateToken(user);
        var newRefreshToken = await IssueRefreshTokenAsync(user);

        await _unitOfWork.CommitAsync();

        return ApiResponse<AuthResponseDto>.Success(new AuthResponseDto
        {
            UserId = user.Id,
            Username = user.Username,
            Token = newAccessToken,
            RefreshToken = newRefreshToken,
            IsEmailVerified = user.IsEmailVerified
        });
    }

    public async Task<ApiResponse<bool>> LogoutAsync(RefreshTokenRequestDto dto)
    {
        var storedToken =
            await _refreshTokenRepository.GetActiveTokenAsync(
                TokenHasher.Hash(dto.RefreshToken));

        if (storedToken is not null)
        {
            storedToken.Revoke();
            await _unitOfWork.CommitAsync();
        }

        return ApiResponse<bool>.Success(true, "خروج با موفقیت انجام شد.");
    }
}
