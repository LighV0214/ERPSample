namespace ERPSample.Domain.Common;

public static class OrganizationCode
{
    public static string Normalize(string code)
    {
        return code.Trim().ToUpperInvariant();
    }
}
