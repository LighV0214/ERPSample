namespace ERPSample.Domain.Entities;

public class Payslip
{
    private Payslip()
    {
    }

    public Payslip(
        Guid payrollRunId,
        Guid employeeId,
        decimal baseSalary,
        decimal allowance,
        decimal deduction,
        decimal tax)
    {
        Id = Guid.NewGuid();
        PayrollRunId = payrollRunId;
        EmployeeId = employeeId;
        BaseSalary = baseSalary;
        Allowance = allowance;
        Deduction = deduction;
        Tax = tax;
        NetSalary = baseSalary + allowance - deduction - tax;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid PayrollRunId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public decimal BaseSalary { get; private set; }
    public decimal Allowance { get; private set; }
    public decimal Deduction { get; private set; }
    public decimal Tax { get; private set; }
    public decimal NetSalary { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public PayrollRun PayrollRun { get; private set; } = default!;
    public Employee Employee { get; private set; } = default!;
}
