using NewsPortal.Application.Common;
using NewsPortal.Application.DTOs.Profile;
using NewsPortal.Application.DTOs.User;

namespace NewsPortal.Application.Service.User
{
    public interface IUserService
    {
        Task<ApiResponse<UserProfileDto>> GetByIdAsync(int id);

        Task<ApiResponse<UserProfileDto>> UpdateAsync(
            int id,
            UpdateProfileDto dto);

        Task<ApiResponse<bool>> ChangePasswordAsync(
            int id,
            ChangedPasswordDto dto);

        Task<ApiResponse<IReadOnlyList<UserDto>>> GetAllUsersAsync();

        /// <param name="actingUserId">The admin who performs the change.</param>
        Task<ApiResponse<UserDto>> ChangeRoleAsync(
            int id,
            ChangeUserRoleDto dto,
            int actingUserId);

        /// <summary>
        /// Activates or deactivates an account. A deactivated user can no
        /// longer sign in and every active session is revoked.
        /// </summary>
        Task<ApiResponse<UserDto>> SetActiveStatusAsync(
            int id,
            bool isActive,
            int actingUserId);
    }
}
