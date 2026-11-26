using Microsoft.AspNetCore.Authorization;
using NewsPortal.Application.Repositories;
using System.Security.Claims;

namespace NewsPortal.API.Authorization;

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
        var userIdClaim = context.User
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userIdClaim, out var userId))
        {
            return;
        }

        var user = await _userRepository.GetByIdAsync(userId);

        if (user is not null &&
            user.IsActive &&
            user.IsEmailVerified)
        {
            context.Succeed(requirement);
        }
    }
}