using ERPSample.Domain.Common;

namespace ERPSample.Domain.Entities;

public class LegalEntityVersion
{
    private LegalEntityVersion()
    {
    }

    public LegalEntityVersion(
        string legalEntityCode,
        string companyCode,
        string? parentLegalEntityCode,
        string name,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo)
    {
        EffectivePeriod.EnsureValid(effectiveFrom, effectiveTo);

        Id = Guid.NewGuid();
        LegalEntityCode = OrganizationCode.Normalize(legalEntityCode);
        CompanyCode = OrganizationCode.Normalize(companyCode);
        ParentLegalEntityCode = parentLegalEntityCode is null
            ? null
            : OrganizationCode.Normalize(parentLegalEntityCode);
        Name = name.Trim();
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string LegalEntityCode { get; private set; } = default!;
    public string CompanyCode { get; private set; } = default!;
    public string? ParentLegalEntityCode { get; private set; }
    public string Name { get; private set; } = default!;
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }

    public LegalEntity LegalEntity { get; private set; } = default!;
    public Company Company { get; private set; } = default!;
    public LegalEntity? ParentLegalEntity { get; private set; }

    public bool IsEffectiveOn(DateOnly asOfDate)
    {
        return EffectivePeriod.IsEffectiveOn(EffectiveFrom, EffectiveTo, asOfDate);
    }
}
