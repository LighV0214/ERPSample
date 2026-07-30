using ERPSample.Domain.Common;

namespace ERPSample.Domain.Entities;

public class CompanyVersion
{
    private CompanyVersion()
    {
    }

    public CompanyVersion(
        string companyCode,
        string groupCode,
        string name,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo)
    {
        EffectivePeriod.EnsureValid(effectiveFrom, effectiveTo);

        Id = Guid.NewGuid();
        CompanyCode = OrganizationCode.Normalize(companyCode);
        GroupCode = OrganizationCode.Normalize(groupCode);
        Name = name.Trim();
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string CompanyCode { get; private set; } = default!;
    public string GroupCode { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }

    public Company Company { get; private set; } = default!;
    public OrganizationGroup Group { get; private set; } = default!;

    public bool IsEffectiveOn(DateOnly asOfDate)
    {
        return EffectivePeriod.IsEffectiveOn(EffectiveFrom, EffectiveTo, asOfDate);
    }
}
