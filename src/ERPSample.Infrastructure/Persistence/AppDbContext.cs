using Microsoft.EntityFrameworkCore;
using ERPSample.Domain.Entities;
using ERPSample.Domain.Enums;

namespace ERPSample.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<OrganizationGroup> OrganizationGroups => Set<OrganizationGroup>();
    public DbSet<OrganizationGroupVersion> OrganizationGroupVersions => Set<OrganizationGroupVersion>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<CompanyVersion> CompanyVersions => Set<CompanyVersion>();
    public DbSet<LegalEntity> LegalEntities => Set<LegalEntity>();
    public DbSet<LegalEntityVersion> LegalEntityVersions => Set<LegalEntityVersion>();
    public DbSet<BusinessUnit> BusinessUnits => Set<BusinessUnit>();
    public DbSet<BusinessUnitVersion> BusinessUnitVersions => Set<BusinessUnitVersion>();
    public DbSet<Division> Divisions => Set<Division>();
    public DbSet<DivisionVersion> DivisionVersions => Set<DivisionVersion>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<DepartmentVersion> DepartmentVersions => Set<DepartmentVersion>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<PositionVersion> PositionVersions => Set<PositionVersion>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<PayrollRun> PayrollRuns => Set<PayrollRun>();
    public DbSet<Payslip> Payslips => Set<Payslip>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(user => user.Id)
                .HasName("pk_users");

            entity.Property(user => user.Id)
                .HasColumnName("id");

            entity.Property(user => user.Email)
                .HasColumnName("email")
                .HasMaxLength(256)
                .IsRequired();

            entity.HasIndex(user => user.Email)
                .IsUnique()
                .HasDatabaseName("ix_users_email");

            entity.Property(user => user.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(512)
                .IsRequired();

            entity.Property(user => user.Role)
                .HasColumnName("role")
                .HasConversion(
                    role => role.ToString(),
                    value => Enum.Parse<UserRole>(value))
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(user => user.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
        });

        modelBuilder.ConfigureOrganizationModel();

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("departments");

            entity.HasKey(department => department.Id)
                .HasName("pk_departments");

            entity.Property(department => department.Id)
                .HasColumnName("id");

            entity.Property(department => department.Code)
                .HasColumnName("code")
                .HasMaxLength(32)
                .IsRequired();

            entity.HasAlternateKey(department => department.Code)
                .HasName("ak_departments_code");

            entity.Property(department => department.Name)
                .HasColumnName("name")
                .HasMaxLength(160)
                .IsRequired();

            entity.Property(department => department.IsActive)
                .HasColumnName("is_active")
                .IsRequired();

            entity.Property(department => department.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("employees");

            entity.HasKey(employee => employee.Id)
                .HasName("pk_employees");

            entity.Property(employee => employee.Id)
                .HasColumnName("id");

            entity.Property(employee => employee.EmployeeCode)
                .HasColumnName("employee_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.HasIndex(employee => employee.EmployeeCode)
                .IsUnique()
                .HasDatabaseName("ix_employees_employee_code");

            entity.HasIndex(employee => employee.DepartmentCode)
                .HasDatabaseName("ix_employees_department_code");

            entity.Property(employee => employee.FirstName)
                .HasColumnName("first_name")
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(employee => employee.LastName)
                .HasColumnName("last_name")
                .HasMaxLength(120)
                .IsRequired();

            entity.Property(employee => employee.WorkEmail)
                .HasColumnName("work_email")
                .HasMaxLength(256)
                .IsRequired();

            entity.HasIndex(employee => employee.WorkEmail)
                .IsUnique()
                .HasDatabaseName("ix_employees_work_email");

            entity.Property(employee => employee.DepartmentCode)
                .HasColumnName("department_code")
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(employee => employee.HireDate)
                .HasColumnName("hire_date")
                .IsRequired();

            entity.Property(employee => employee.BaseSalary)
                .HasColumnName("base_salary")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(employee => employee.Status)
                .HasColumnName("status")
                .HasConversion(
                    status => status.ToString(),
                    value => Enum.Parse<EmployeeStatus>(value))
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(employee => employee.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.HasOne(employee => employee.Department)
                .WithMany()
                .HasForeignKey(employee => employee.DepartmentCode)
                .HasPrincipalKey(department => department.Code)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_employees_departments_department_code");
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.ToTable("attendance_records");

            entity.HasKey(attendance => attendance.Id)
                .HasName("pk_attendance_records");

            entity.Property(attendance => attendance.Id)
                .HasColumnName("id");

            entity.Property(attendance => attendance.EmployeeId)
                .HasColumnName("employee_id")
                .IsRequired();

            entity.Property(attendance => attendance.WorkDate)
                .HasColumnName("work_date")
                .IsRequired();

            entity.HasIndex(attendance => new { attendance.EmployeeId, attendance.WorkDate })
                .IsUnique()
                .HasDatabaseName("ix_attendance_records_employee_id_work_date");

            entity.Property(attendance => attendance.CheckInAt)
                .HasColumnName("check_in_at");

            entity.Property(attendance => attendance.CheckOutAt)
                .HasColumnName("check_out_at");

            entity.Property(attendance => attendance.Status)
                .HasColumnName("status")
                .HasConversion(
                    status => status.ToString(),
                    value => Enum.Parse<AttendanceStatus>(value))
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(attendance => attendance.Note)
                .HasColumnName("note")
                .HasMaxLength(512);

            entity.Property(attendance => attendance.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.HasOne(attendance => attendance.Employee)
                .WithMany()
                .HasForeignKey(attendance => attendance.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_attendance_records_employees_employee_id");
        });

        modelBuilder.Entity<PayrollRun>(entity =>
        {
            entity.ToTable("payroll_runs");

            entity.HasKey(payrollRun => payrollRun.Id)
                .HasName("pk_payroll_runs");

            entity.Property(payrollRun => payrollRun.Id)
                .HasColumnName("id");

            entity.Property(payrollRun => payrollRun.Year)
                .HasColumnName("year")
                .IsRequired();

            entity.Property(payrollRun => payrollRun.Month)
                .HasColumnName("month")
                .IsRequired();

            entity.HasIndex(payrollRun => new { payrollRun.Year, payrollRun.Month })
                .IsUnique()
                .HasDatabaseName("ix_payroll_runs_year_month");

            entity.Property(payrollRun => payrollRun.Status)
                .HasColumnName("status")
                .HasConversion(
                    status => status.ToString(),
                    value => Enum.Parse<PayrollRunStatus>(value))
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(payrollRun => payrollRun.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();
        });

        modelBuilder.Entity<Payslip>(entity =>
        {
            entity.ToTable("payslips");

            entity.HasKey(payslip => payslip.Id)
                .HasName("pk_payslips");

            entity.Property(payslip => payslip.Id)
                .HasColumnName("id");

            entity.Property(payslip => payslip.PayrollRunId)
                .HasColumnName("payroll_run_id")
                .IsRequired();

            entity.Property(payslip => payslip.EmployeeId)
                .HasColumnName("employee_id")
                .IsRequired();

            entity.HasIndex(payslip => new { payslip.PayrollRunId, payslip.EmployeeId })
                .IsUnique()
                .HasDatabaseName("ix_payslips_payroll_run_id_employee_id");

            entity.HasIndex(payslip => payslip.EmployeeId)
                .HasDatabaseName("ix_payslips_employee_id");

            entity.Property(payslip => payslip.BaseSalary)
                .HasColumnName("base_salary")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(payslip => payslip.Allowance)
                .HasColumnName("allowance")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(payslip => payslip.Deduction)
                .HasColumnName("deduction")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(payslip => payslip.Tax)
                .HasColumnName("tax")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(payslip => payslip.NetSalary)
                .HasColumnName("net_salary")
                .HasPrecision(18, 2)
                .IsRequired();

            entity.Property(payslip => payslip.CreatedAt)
                .HasColumnName("created_at")
                .IsRequired();

            entity.HasOne(payslip => payslip.PayrollRun)
                .WithMany()
                .HasForeignKey(payslip => payslip.PayrollRunId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_payslips_payroll_runs_payroll_run_id");

            entity.HasOne(payslip => payslip.Employee)
                .WithMany()
                .HasForeignKey(payslip => payslip.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_payslips_employees_employee_id");
        });
    }
}

