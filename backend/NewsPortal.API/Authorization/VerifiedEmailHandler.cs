using Microsoft.AspNetCore.Authorization;
using NewsPortal.Application.Repositories;
using NewsPortal.Domain.Constants;
using System.Security.Claims;

namespace NewsPortal.API.Authorization;

/// <summary>
/// Checks the database (not the token) so that verifying the email takes
/// effect immediately, without waiting for a new access token.
/// </summary>
public sealed class VerifiedEmailHandler
    : AuthorizationHandler<VerifiedEmailRequirement>
{
    private readonly IUserRepository _userRepository;

    public VerifiedEmailHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        VerifiedEmailRequirement requirement)
    {
        var userIdClaim =
            context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
        {
            return;
        }

        var user = await _userRepository.GetByIdAsync(userId);

        if (user is null || !user.IsActive)
        {
            return;
        }

        if (user.IsEmailVerified ||
            string.Equals(
                user.Role?.Name,
                RoleNames.Admin,
                StringComparison.Ordinal))
        {
            context.Succeed(requirement);
        }
    }
}
