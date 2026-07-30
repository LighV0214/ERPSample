using ERPSample.Domain.Common;

namespace ERPSample.Domain.Entities;

public class PositionVersion
{
    private PositionVersion()
    {
    }

    public PositionVersion(
        string positionCode,
        string companyCode,
        string departmentCode,
        string name,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo)
    {
        EffectivePeriod.EnsureValid(effectiveFrom, effectiveTo);

        Id = Guid.NewGuid();
        PositionCode = OrganizationCode.Normalize(positionCode);
        CompanyCode = OrganizationCode.Normalize(companyCode);
        DepartmentCode = OrganizationCode.Normalize(departmentCode);
        Name = name.Trim();
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string PositionCode { get; private set; } = default!;
    public string CompanyCode { get; private set; } = default!;
    public string DepartmentCode { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }

    public Position Position { get; private set; } = default!;
    public Company Company { get; private set; } = default!;
    public Department Department { get; private set; } = default!;

    public bool IsEffectiveOn(DateOnly asOfDate)
    {
        return EffectivePeriod.IsEffectiveOn(EffectiveFrom, EffectiveTo, asOfDate);
    }
}
