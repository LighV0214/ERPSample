namespace ERPSample.Domain.Common;

public static class EffectivePeriod
{
    public static void EnsureValid(DateOnly effectiveFrom, DateOnly? effectiveTo)
    {
        if (effectiveTo is not null && effectiveTo <= effectiveFrom)
        {
            throw new ArgumentException("Effective end date must be later than effective start date.");
        }
    }

    public static bool IsEffectiveOn(DateOnly effectiveFrom, DateOnly? effectiveTo, DateOnly asOfDate)
    {
        return effectiveFrom <= asOfDate && (effectiveTo is null || effectiveTo > asOfDate);
    }
}
