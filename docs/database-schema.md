# ERPSample Database Schema

## users

- `id` uuid primary key
- `email` varchar(256), required, unique
- `password_hash` varchar(512), required
- `role` varchar(32), required
- `created_at` timestamptz, required

## organization_groups

- `id` uuid primary key
- `code` varchar(32), required, unique
- `created_at` timestamptz, required

## organization_group_versions

- `id` uuid primary key
- `group_code` varchar(32), required, foreign key to `organization_groups.code`
- `name` varchar(160), required
- `effective_from` date, required
- `effective_to` date, optional, exclusive
- `is_active` boolean, required
- `created_at` timestamptz, required

PostgreSQL constraints:

- unique `group_code`, `effective_from`
- exclusion constraint with `btree_gist` prevents overlapping effective date ranges per `group_code`
- `effective_to` must be null or greater than `effective_from`

## companies

- `id` uuid primary key
- `code` varchar(32), required, unique
- `created_at` timestamptz, required

## company_versions

- `id` uuid primary key
- `company_code` varchar(32), required, foreign key to `companies.code`
- `group_code` varchar(32), required, foreign key to `organization_groups.code`
- `name` varchar(160), required
- `effective_from` date, required
- `effective_to` date, optional, exclusive
- `is_active` boolean, required
- `created_at` timestamptz, required

PostgreSQL constraints:

- unique `company_code`, `effective_from`
- exclusion constraint with `btree_gist` prevents overlapping effective date ranges per `company_code`
- `effective_to` must be null or greater than `effective_from`

## legal_entities

- `id` uuid primary key
- `code` varchar(32), required, unique
- `created_at` timestamptz, required

## legal_entity_versions

- `id` uuid primary key
- `legal_entity_code` varchar(32), required, foreign key to `legal_entities.code`
- `company_code` varchar(32), required, foreign key to `companies.code`
- `parent_legal_entity_code` varchar(32), optional, foreign key to `legal_entities.code`
- `name` varchar(160), required
- `effective_from` date, required
- `effective_to` date, optional, exclusive
- `is_active` boolean, required
- `created_at` timestamptz, required

PostgreSQL constraints:

- unique `legal_entity_code`, `effective_from`
- exclusion constraint with `btree_gist` prevents overlapping effective date ranges per `legal_entity_code`
- `parent_legal_entity_code` cannot equal `legal_entity_code`

## business_units

- `id` uuid primary key
- `code` varchar(32), required, unique
- `created_at` timestamptz, required

## business_unit_versions

- `id` uuid primary key
- `business_unit_code` varchar(32), required, foreign key to `business_units.code`
- `company_code` varchar(32), required, foreign key to `companies.code`
- `parent_business_unit_code` varchar(32), optional, foreign key to `business_units.code`
- `name` varchar(160), required
- `effective_from` date, required
- `effective_to` date, optional, exclusive
- `is_active` boolean, required
- `created_at` timestamptz, required

PostgreSQL constraints:

- unique `business_unit_code`, `effective_from`
- exclusion constraint with `btree_gist` prevents overlapping effective date ranges per `business_unit_code`
- `parent_business_unit_code` cannot equal `business_unit_code`

## divisions

- `id` uuid primary key
- `code` varchar(32), required, unique
- `created_at` timestamptz, required

## division_versions

- `id` uuid primary key
- `division_code` varchar(32), required, foreign key to `divisions.code`
- `company_code` varchar(32), required, foreign key to `companies.code`
- `business_unit_code` varchar(32), required, foreign key to `business_units.code`
- `name` varchar(160), required
- `effective_from` date, required
- `effective_to` date, optional, exclusive
- `is_active` boolean, required
- `created_at` timestamptz, required

PostgreSQL constraints:

- unique `division_code`, `effective_from`
- exclusion constraint with `btree_gist` prevents overlapping effective date ranges per `division_code`

## departments

- `id` uuid primary key
- `code` varchar(32), required, unique
- `name` varchar(160), required
- `is_active` boolean, required
- `created_at` timestamptz, required

## department_versions

- `id` uuid primary key
- `department_code` varchar(32), required, foreign key to `departments.code`
- `company_code` varchar(32), required, foreign key to `companies.code`
- `legal_entity_code` varchar(32), required, foreign key to `legal_entities.code`
- `business_unit_code` varchar(32), required, foreign key to `business_units.code`
- `division_code` varchar(32), required, foreign key to `divisions.code`
- `parent_department_code` varchar(32), optional, foreign key to `departments.code`
- `name` varchar(160), required
- `effective_from` date, required
- `effective_to` date, optional, exclusive
- `is_active` boolean, required
- `created_at` timestamptz, required

PostgreSQL constraints:

- unique `department_code`, `effective_from`
- exclusion constraint with `btree_gist` prevents overlapping effective date ranges per `department_code`
- `parent_department_code` cannot equal `department_code`

## positions

- `id` uuid primary key
- `code` varchar(32), required, unique
- `created_at` timestamptz, required

## position_versions

- `id` uuid primary key
- `position_code` varchar(32), required, foreign key to `positions.code`
- `company_code` varchar(32), required, foreign key to `companies.code`
- `department_code` varchar(32), required, foreign key to `departments.code`
- `name` varchar(160), required
- `effective_from` date, required
- `effective_to` date, optional, exclusive
- `is_active` boolean, required
- `created_at` timestamptz, required

PostgreSQL constraints:

- unique `position_code`, `effective_from`
- exclusion constraint with `btree_gist` prevents overlapping effective date ranges per `position_code`

## employees

- `id` uuid primary key
- `employee_code` varchar(32), required, unique
- `first_name` varchar(120), required
- `last_name` varchar(120), required
- `work_email` varchar(256), required, unique
- `department_code` varchar(32), required, foreign key to `departments.code`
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
