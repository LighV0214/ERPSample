namespace ERPSample.Api.Auth;

public static class AuthorizationPolicies
{
    public const string AdminOnly = nameof(AdminOnly);
    public const string HrManagerOrAdmin = nameof(HrManagerOrAdmin);
    public const string PayrollOfficerOrAdmin = nameof(PayrollOfficerOrAdmin);
}
