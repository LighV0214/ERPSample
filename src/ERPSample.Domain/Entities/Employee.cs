using ERPSample.Domain.Enums;

namespace ERPSample.Domain.Entities;

public class Employee
{
    private Employee()
    {
    }

    public Employee(
        string employeeCode,
        string firstName,
        string lastName,
        string workEmail,
        string departmentCode,
        DateOnly hireDate,
        decimal baseSalary)
    {
        Id = Guid.NewGuid();
        EmployeeCode = NormalizeEmployeeCode(employeeCode);
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        WorkEmail = NormalizeEmail(workEmail);
        DepartmentCode = Department.NormalizeCode(departmentCode);
        HireDate = hireDate;
        BaseSalary = baseSalary;
        Status = EmployeeStatus.Active;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string EmployeeCode { get; private set; } = default!;
    public string FirstName { get; private set; } = default!;
    public string LastName { get; private set; } = default!;
    public string WorkEmail { get; private set; } = default!;
    public string DepartmentCode { get; private set; } = default!;
    public DateOnly HireDate { get; private set; }
    public decimal BaseSalary { get; private set; }
    public EmployeeStatus Status { get; private set; } = EmployeeStatus.Active;
    public DateTime CreatedAt { get; private set; }

    public Department Department { get; private set; } = default!;

    public static string NormalizeEmployeeCode(string employeeCode)
    {
        return employeeCode.Trim().ToUpperInvariant();
    }

    public static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }
}
