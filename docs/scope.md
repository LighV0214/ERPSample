# ERPSample Mini CoreHR Platform Scope

## Product goal

ERPSample is a small HR/ERP backend focused on core employee operations, payroll preparation, attendance tracking, and basic reporting. The first version should be useful as an API-first backend and simple enough to evolve module by module.

## Initial modules

1. Identity
   - Register and login with JWT.
   - Roles: Employee, Manager, HrManager, PayrollOfficer, Admin.
   - Protect write operations by role.

2. Organization structure
   - Manage organization groups and companies.
   - Model two parallel organization branches from company:
     - Legal branch: Group -> Company -> LegalEntity -> Department.
     - Internal management branch: Company -> BusinessUnit -> Division -> Department.
   - Keep Department as the convergence point for LegalEntityCode, BusinessUnitCode, DivisionCode, and ParentDepartmentCode.
   - Link organization records by code and resolve display data by effective date.
   - Store position catalog under Department.

3. Employee
   - Create, update, list, and view employees.
   - Store employee code, name, work email, department, hire date, base salary, and status.
   - Keep employee code and work email unique.

4. Attendance
   - Record one attendance entry per employee per work date.
   - Track status, check-in, check-out, and note.

5. Payroll
   - Create monthly payroll runs.
   - Generate payslips from employee base salary and simple allowance, deduction, and tax values.
   - Prevent duplicate payslip per employee per payroll run.

6. Reporting
   - Employee headcount by department.
   - Attendance summary by month.
   - Payroll summary by payroll run.

## Delivery phases

### Phase 0: Foundation

Status: completed.

- Rename solution and namespaces from Sample to ERPSample.
- Remove old commerce placeholders.
- Add first HR domain model and EF schema.
- Add architecture notes and ADRs.

### Phase 1: Identity hardening

Status: completed.

- [x] Keep current Auth endpoints.
- [x] Add current-user endpoint.
- [x] Add role-based authorization policies.
- [x] Add admin-only user role assignment.
- [x] Add integration tests for register, login, and protected endpoint access.

### Phase 2: Organization Structure, Department, and Employee MVP

- Add PostgreSQL-backed organization structure entities.
- Add effective-dated versions for Group, Company, LegalEntity, BusinessUnit, Division, Department, and Position.
- Add database constraints for effective date ranges and non-overlapping versions per code.
- Add department commands and queries using as-of date resolution.
- Add employee commands and queries.
- Add validation rules and duplicate checks.
- Add API contracts and controllers.
- Add EF migration for HR tables.

### Phase 3: Attendance MVP

- Add attendance upsert by employee and date.
- Add monthly attendance query.
- Add authorization rules for HR and managers.
- Add validations for duplicate and invalid dates.

### Phase 4: Payroll MVP

- Add payroll run create, calculate, approve, and pay commands.
- Add payslip list and detail queries.
- Keep payroll formula intentionally simple for v1.
- Add tests for duplicate run and duplicate payslip protection.

### Phase 5: Reporting

- Add read-only reporting queries.
- Add export-friendly DTOs.
- Add indexes if query performance requires them.

## Out of scope for v1

- Multi-tenant companies beyond the Group -> Company hierarchy.
- Complex tax, insurance, and regional payroll compliance.
- Leave approval workflows.
- Document storage.
- Full audit trail beyond created timestamps.
- Frontend UI.
