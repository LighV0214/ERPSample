using ERPSample.Domain.Enums;

namespace ERPSample.Domain.Entities;

public class PayrollRun
{
    private PayrollRun()
    {
    }

    public PayrollRun(int year, int month)
    {
        Id = Guid.NewGuid();
        Year = year;
        Month = month;
        Status = PayrollRunStatus.Draft;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public int Year { get; private set; }
    public int Month { get; private set; }
    public PayrollRunStatus Status { get; private set; } = PayrollRunStatus.Draft;
    public DateTime CreatedAt { get; private set; }
}
