using ERPSample.Domain.Common;

namespace ERPSample.Domain.Entities;

public class Department
{
    private Department()
    {
    }

    public Department(string code, string name)
    {
        Id = Guid.NewGuid();
        Code = NormalizeCode(code);
        Name = name.Trim();
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }

    public static string NormalizeCode(string code)
    {
        return OrganizationCode.Normalize(code);
    }
}
