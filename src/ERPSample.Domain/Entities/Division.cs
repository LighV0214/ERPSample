using ERPSample.Domain.Common;

namespace ERPSample.Domain.Entities;

public class Division
{
    private Division()
    {
    }

    public Division(string code)
    {
        Id = Guid.NewGuid();
        Code = OrganizationCode.Normalize(code);
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }
}
