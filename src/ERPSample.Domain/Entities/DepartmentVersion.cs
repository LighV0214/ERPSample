using ERPSample.Domain.Common;

namespace ERPSample.Domain.Entities;

public class DepartmentVersion
{
    private DepartmentVersion()
    {
    }

    public DepartmentVersion(
        string departmentCode,
        string companyCode,
        string legalEntityCode,
        string businessUnitCode,
        string divisionCode,
        string? parentDepartmentCode,
        string name,
        DateOnly effectiveFrom,
        DateOnly? effectiveTo)
    {
        EffectivePeriod.EnsureValid(effectiveFrom, effectiveTo);

        Id = Guid.NewGuid();
        DepartmentCode = OrganizationCode.Normalize(departmentCode);
        CompanyCode = OrganizationCode.Normalize(companyCode);
        LegalEntityCode = OrganizationCode.Normalize(legalEntityCode);
        BusinessUnitCode = OrganizationCode.Normalize(businessUnitCode);
        DivisionCode = OrganizationCode.Normalize(divisionCode);
        ParentDepartmentCode = parentDepartmentCode is null
            ? null
            : OrganizationCode.Normalize(parentDepartmentCode);
        Name = name.Trim();
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string DepartmentCode { get; private set; } = default!;
    public string CompanyCode { get; private set; } = default!;
    public string LegalEntityCode { get; private set; } = default!;
    public string BusinessUnitCode { get; private set; } = default!;
    public string DivisionCode { get; private set; } = default!;
    public string? ParentDepartmentCode { get; private set; }
    public string Name { get; private set; } = default!;
    public DateOnly EffectiveFrom { get; private set; }
    public DateOnly? EffectiveTo { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }

    public Department Department { get; private set; } = default!;
    public Company Company { get; private set; } = default!;
    public LegalEntity LegalEntity { get; private set; } = default!;
    public BusinessUnit BusinessUnit { get; private set; } = default!;
    public Division Division { get; private set; } = default!;
    public Department? ParentDepartment { get; private set; }

    public bool IsEffectiveOn(DateOnly asOfDate)
    {
        return EffectivePeriod.IsEffectiveOn(EffectiveFrom, EffectiveTo, asOfDate);
    }
}
