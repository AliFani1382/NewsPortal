namespace NewsPortal.API.Authorization;

public static class AuthorizationPolicies
{
    /// <summary>
    /// Requires an active account with a verified email (admins are exempt).
    /// </summary>
    public const string VerifiedEmail = "VerifiedEmail";
}
