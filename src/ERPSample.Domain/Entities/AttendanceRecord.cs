using ERPSample.Domain.Enums;

namespace ERPSample.Domain.Entities;

public class AttendanceRecord
{
    private AttendanceRecord()
    {
    }

    public AttendanceRecord(Guid employeeId, DateOnly workDate, AttendanceStatus status)
    {
        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        WorkDate = workDate;
        Status = status;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public DateOnly WorkDate { get; private set; }
    public TimeOnly? CheckInAt { get; private set; }
    public TimeOnly? CheckOutAt { get; private set; }
    public AttendanceStatus Status { get; private set; }
    public string? Note { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Employee Employee { get; private set; } = default!;
}
