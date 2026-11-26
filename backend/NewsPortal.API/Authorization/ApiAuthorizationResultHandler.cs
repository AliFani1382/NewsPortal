using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using NewsPortal.Application.Common;

namespace NewsPortal.API.Authorization;

/// <summary>
/// Returns the usual ApiResponse JSON for 403 responses (so the frontend can
/// show a meaningful message, e.g. "verify your email first").
/// 401 challenges keep the default behaviour.
/// </summary>
public sealed class ApiAuthorizationResultHandler
    : IAuthorizationMiddlewareResultHandler
{
    private readonly AuthorizationMiddlewareResultHandler _default = new();

    public async Task HandleAsync(
        RequestDelegate next,
        HttpContext context,
        AuthorizationPolicy policy,
        PolicyAuthorizationResult authorizeResult)
    {
        if (authorizeResult.Forbidden)
        {
            var emailNotVerified =
                authorizeResult.AuthorizationFailure?
                    .FailedRequirements
                    .OfType<VerifiedEmailRequirement>()
                    .Any() == true;

            var message = emailNotVerified
                ? "برای انجام این عملیات ابتدا باید ایمیل خود را تأیید کنید."
                : "شما اجازه دسترسی به این بخش را ندارید.";

            context.Response.StatusCode = StatusCodes.Status403Forbidden;

            await context.Response.WriteAsJsonAsync(
                ApiResponse.Failure(ApiErrorCode.Forbidden, message));

            return;
        }

        await _default.HandleAsync(
            next,
            context,
            policy,
            authorizeResult);
    }
}
