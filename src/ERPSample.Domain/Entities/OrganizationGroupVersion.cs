using ERPSample.Domain.Common;

namespace ERPSample.Domain.Entities;

public class OrganizationGroupVersion
{
    private OrganizationGroupVersion()
    {
    }

    public OrganizationGroupVersion(string groupCode, string name, DateOnly effectiveFrom, DateOnly? effectiveTo)
    {
        EffectivePeriod.EnsureValid(effectiveFrom, effectiveTo);

        Id = Guid.NewGuid();
        GroupCode = OrganizationCode.Normalize(groupCode);
        Name = name.Trim();
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string GroupCode { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }

    public OrganizationGroup Group { get; private set; } = default!;

    public bool IsEffectiveOn(DateOnly asOfDate)
    {
        return EffectivePeriod.IsEffectiveOn(EffectiveFrom, EffectiveTo, asOfDate);
    }
}
