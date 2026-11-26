using Microsoft.Extensions.Logging;
using NewsPortal.Application.Common;
using NewsPortal.Application.Common.Interfaces;
using NewsPortal.Application.Common.Security;
using NewsPortal.Application.DTOs.Profile;
using NewsPortal.Application.DTOs.User;
using NewsPortal.Application.Interfaces;
using NewsPortal.Application.Repositories;
using EmailVerificationTokenEntity = NewsPortal.Domain.Entities.EmailVerificationToken;
using UserEntity = NewsPortal.Domain.Entities.User;

namespace NewsPortal.Application.Service.User
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IEmailVerificationTokenRepository _emailVerificationTokenRepository;
        private readonly IEmailService _emailService;
        private readonly ILogger<UserService> _logger;

        public UserService(
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IUnitOfWork unitOfWork,
            IPasswordHasher passwordHasher,
            IRefreshTokenRepository refreshTokenRepository,
            IEmailVerificationTokenRepository emailVerificationTokenRepository,
            IEmailService emailService,
            ILogger<UserService> logger)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
            _refreshTokenRepository = refreshTokenRepository;
            _emailVerificationTokenRepository = emailVerificationTokenRepository;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<ApiResponse<UserProfileDto>> GetByIdAsync(int id)
        {
            var user =
                await _userRepository.GetByIdAsync(id);

            if (user is null)
            {
                return ApiResponse<UserProfileDto>.Failure(
                    ApiErrorCode.NotFound,
                    "کاربر مورد نظر پیدا نشد.");
            }

            return ApiResponse<UserProfileDto>
                .Success(MapToDto(user));
        }

        public async Task<ApiResponse<UserProfileDto>> UpdateAsync(
            int id,
            UpdateProfileDto dto)
        {
            var user =
                await _userRepository.GetByIdAsync(id);

            if (user is null)
            {
                return ApiResponse<UserProfileDto>.Failure(
                    ApiErrorCode.NotFound,
                    "کاربر پیدا نشد.");
            }

            var email = dto.Email.Trim();

            var emailChanged = !string.Equals(
                user.Email,
                email,
                StringComparison.OrdinalIgnoreCase);

            if (emailChanged)
            {
                var emailExists =
                    await _userRepository.ExistsByEmailAsync(
                        email,
                        id);

                if (emailExists)
                {
                    return ApiResponse<UserProfileDto>.Failure(
                        ApiErrorCode.Conflict,
                        "این ایمیل قبلاً توسط کاربر دیگری استفاده شده است.");
                }
            }

            user.UpdateProfile(
                dto.FullName.Trim(),
                email);

            string? rawVerificationToken = null;

            if (emailChanged)
            {
                // The new address has to be verified again: invalidate the old
                // links and create a fresh one.
                var oldTokens =
                    await _emailVerificationTokenRepository
                        .GetValidTokensByUserIdAsync(user.Id);

                foreach (var oldToken in oldTokens)
                {
                    oldToken.MarkAsUsed();
                }

                rawVerificationToken = TokenHasher.GenerateToken();

                await _emailVerificationTokenRepository.AddAsync(
                    new EmailVerificationTokenEntity(
                        user.Id,
                        TokenHasher.Hash(rawVerificationToken),
                        DateTime.UtcNow.AddHours(24)));
            }

            _userRepository.Update(user);
            await _unitOfWork.CommitAsync();

            if (rawVerificationToken is not null)
            {
                try
                {
                    await _emailService.SendEmailVerificationEmailAsync(
                        user.Email,
                        rawVerificationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Failed to send the verification e-mail after an e-mail change.");
                }
            }

            return ApiResponse<UserProfileDto>.Success(MapToDto(user));
        }

        public async Task<ApiResponse<bool>> ChangePasswordAsync(
            int id,
            ChangedPasswordDto dto)
        {
            var user =
                await _userRepository.GetByIdAsync(id);

            if (user is null)
            {
                return ApiResponse<bool>.Failure(
                    ApiErrorCode.NotFound,
                    "کاربر مورد نظر پیدا نشد.");
            }

            var currentPasswordIsValid =
                _passwordHasher.Verify(
                    dto.CurrentPassword,
                    user.PasswordHash);

            if (!currentPasswordIsValid)
            {
                return ApiResponse<bool>.Failure(
                    ApiErrorCode.BadRequest,
                    "رمز عبور فعلی صحیح نیست.");
            }

            var newPasswordHash =
                _passwordHasher.Hash(dto.NewPassword);

            user.ChangePassword(
                newPasswordHash);

            // Other devices must sign in again with the new password.
            await _refreshTokenRepository.RevokeAllActiveForUserAsync(user.Id);

            _userRepository.Update(user);
            await _unitOfWork.CommitAsync();

            return ApiResponse<bool>
                .Success(
                    true,
                    "رمز عبور با موفقیت تغییر کرد.");
        }

        public async Task<ApiResponse<IReadOnlyList<UserDto>>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();

            var dtos = users
                .Select(MapToUserDto)
                .ToList();

            return ApiResponse<IReadOnlyList<UserDto>>.Success(dtos);
        }

        public async Task<ApiResponse<UserDto>> ChangeRoleAsync(
            int id,
            ChangeUserRoleDto dto,
            int actingUserId)
        {
            // Prevents an admin from demoting themselves (and therefore the
            // last admin from locking everyone out).
            if (id == actingUserId)
            {
                return ApiResponse<UserDto>.Failure(
                    ApiErrorCode.Forbidden,
                    "نمی‌توانید نقش حساب کاربری خودتان را تغییر دهید.");
            }

            var user =
                await _userRepository.GetByIdAsync(id);

            if (user is null)
            {
                return ApiResponse<UserDto>.Failure(
                    ApiErrorCode.NotFound,
                    "کاربر مورد نظر پیدا نشد.");
            }

            var role =
                await _roleRepository.GetNameAsync(dto.Role);

            if (role is null)
            {
                return ApiResponse<UserDto>.Failure(
                    ApiErrorCode.ValidationError,
                    "نقش وارد شده معتبر نیست.");
            }

            user.ChangeRole(role.Id);

            // The user signs in again and gets a token with the new role.
            await _refreshTokenRepository.RevokeAllActiveForUserAsync(user.Id);

            _userRepository.Update(user);
            await _unitOfWork.CommitAsync();

            var updatedDto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = role.Name,
                IsActive = user.IsActive
            };

            return ApiResponse<UserDto>.Success(
                updatedDto,
                "نقش کاربر با موفقیت تغییر کرد.");
        }

        public async Task<ApiResponse<UserDto>> SetActiveStatusAsync(
            int id,
            bool isActive,
            int actingUserId)
        {
            if (id == actingUserId)
            {
                return ApiResponse<UserDto>.Failure(
                    ApiErrorCode.Forbidden,
                    "نمی‌توانید وضعیت حساب کاربری خودتان را تغییر دهید.");
            }

            var user =
                await _userRepository.GetByIdAsync(id);

            if (user is null)
            {
                return ApiResponse<UserDto>.Failure(
                    ApiErrorCode.NotFound,
                    "کاربر مورد نظر پیدا نشد.");
            }

            if (isActive)
            {
                user.Activate();
            }
            else
            {
                user.Deactivate();

                // The access token stops working immediately (it is checked on
                // every request); this also ends the refresh sessions.
                await _refreshTokenRepository.RevokeAllActiveForUserAsync(user.Id);
            }

            _userRepository.Update(user);
            await _unitOfWork.CommitAsync();

            return ApiResponse<UserDto>.Success(
                MapToUserDto(user),
                isActive
                    ? "حساب کاربر فعال شد."
                    : "حساب کاربر غیرفعال شد.");
        }

        private static UserDto MapToUserDto(UserEntity user)
        {
            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role?.Name ?? string.Empty,
                IsActive = user.IsActive
            };
        }

        private static UserProfileDto MapToDto(UserEntity user)
        {
            return new UserProfileDto
            {
                Id = user.Id,
                UserName = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role?.Name ?? string.Empty,
                IsActive = user.IsActive,
                IsEmailVerified = user.IsEmailVerified
            };
        }
    }
}
