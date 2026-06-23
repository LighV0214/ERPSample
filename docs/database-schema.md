# ERPSample Database Schema

## users

- `id` uuid primary key
- `email` varchar(256), required, unique
- `password_hash` varchar(512), required
- `role` varchar(32), required
- `created_at` timestamptz, required

## departments

- `id` uuid primary key
- `code` varchar(32), required, unique
- `name` varchar(160), required
- `is_active` boolean, required
- `created_at` timestamptz, required

## employees

- `id` uuid primary key
- `employee_code` varchar(32), required, unique
- `first_name` varchar(120), required
- `last_name` varchar(120), required
- `work_email` varchar(256), required, unique
- `department_id` uuid, required, foreign key to `departments.id`
- `hire_date` date, required
- `base_salary` numeric(18,2), required
- `status` varchar(32), required
- `created_at` timestamptz, required

## attendance_records

- `id` uuid primary key
- `employee_id` uuid, required, foreign key to `employees.id`
- `work_date` date, required
- `check_in_at` time, optional
- `check_out_at` time, optional
- `status` varchar(32), required
- `note` varchar(512), optional
- `created_at` timestamptz, required

Unique index:

- `employee_id`, `work_date`

## payroll_runs

- `id` uuid primary key
- `year` integer, required
- `month` integer, required
- `status` varchar(32), required
- `created_at` timestamptz, required

Unique index:

- `year`, `month`

## payslips

- `id` uuid primary key
- `payroll_run_id` uuid, required, foreign key to `payroll_runs.id`
- `employee_id` uuid, required, foreign key to `employees.id`
- `base_salary` numeric(18,2), required
- `allowance` numeric(18,2), required
- `deduction` numeric(18,2), required
- `tax` numeric(18,2), required
- `net_salary` numeric(18,2), required
- `created_at` timestamptz, required

Unique index:

- `payroll_run_id`, `employee_id`
