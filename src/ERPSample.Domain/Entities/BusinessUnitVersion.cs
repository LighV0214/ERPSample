using ERPSample.Domain.Common;

namespace ERPSample.Domain.Entities;

public class BusinessUnitVersion
{
    private BusinessUnitVersion()
    {
    }

    public BusinessUnitVersion(
        string businessUnitCode,
        string companyCode,
        string? parentBusinessUnitCode,
        string name,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo)
    {
        EffectivePeriod.EnsureValid(effectiveFrom, effectiveTo);

        Id = Guid.NewGuid();
        BusinessUnitCode = OrganizationCode.Normalize(businessUnitCode);
        CompanyCode = OrganizationCode.Normalize(companyCode);
        ParentBusinessUnitCode = parentBusinessUnitCode is null
            ? null
            : OrganizationCode.Normalize(parentBusinessUnitCode);
        Name = name.Trim();
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string BusinessUnitCode { get; private set; } = default!;
    public string CompanyCode { get; private set; } = default!;
    public string? ParentBusinessUnitCode { get; private set; }
    public string Name { get; private set; } = default!;
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }

    public BusinessUnit BusinessUnit { get; private set; } = default!;
    public Company Company { get; private set; } = default!;
    public BusinessUnit? ParentBusinessUnit { get; private set; }

    public bool IsEffectiveOn(DateOnly asOfDate)
    {
        return EffectivePeriod.IsEffectiveOn(EffectiveFrom, EffectiveTo, asOfDate);
    }
}
