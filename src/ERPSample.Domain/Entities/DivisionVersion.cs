using ERPSample.Domain.Common;

namespace ERPSample.Domain.Entities;

public class DivisionVersion
{
    private DivisionVersion()
    {
    }

    public DivisionVersion(
        string divisionCode,
        string companyCode,
        string businessUnitCode,
        string name,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo)
    {
        EffectivePeriod.EnsureValid(effectiveFrom, effectiveTo);

        Id = Guid.NewGuid();
        DivisionCode = OrganizationCode.Normalize(divisionCode);
        CompanyCode = OrganizationCode.Normalize(companyCode);
        BusinessUnitCode = OrganizationCode.Normalize(businessUnitCode);
        Name = name.Trim();
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string DivisionCode { get; private set; } = default!;
    public string CompanyCode { get; private set; } = default!;
    public string BusinessUnitCode { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }

    public Division Division { get; private set; } = default!;
    public Company Company { get; private set; } = default!;
    public BusinessUnit BusinessUnit { get; private set; } = default!;

    public bool IsEffectiveOn(DateOnly asOfDate)
    {
        return EffectivePeriod.IsEffectiveOn(EffectiveFrom, EffectiveTo, asOfDate);
    }
}
