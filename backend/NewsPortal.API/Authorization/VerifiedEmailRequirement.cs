using Microsoft.AspNetCore.Authorization;

namespace NewsPortal.API.Authorization;

public sealed class VerifiedEmailRequirement : IAuthorizationRequirement
{
}
