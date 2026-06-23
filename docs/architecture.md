# ERPSample Architecture

## Style

ERPSample uses a layered Clean Architecture style:

- `ERPSample.Api`: HTTP controllers, request contracts, middleware, Swagger, and authentication setup.
- `ERPSample.Application`: use cases, commands, queries, validation, and application interfaces.
- `ERPSample.Domain`: entities, enums, and business concepts.
- `ERPSample.Infrastructure`: EF Core persistence, repositories, JWT, password hashing, and external adapters.

## Module boundaries

The initial backend is split by business modules:

- Identity owns users, roles, JWT authentication, and password hashing.
- Department owns the organization unit catalog.
- Employee owns employee profile data and employment status.
- Attendance owns daily employee attendance records.
- Payroll owns monthly payroll runs and payslips.
- Reporting owns read-only projections across HR data.

Modules should be implemented through Application commands and queries. Infrastructure should provide persistence and external concerns only.

## Request flow

1. HTTP request reaches `ERPSample.Api`.
2. Controller maps request contract to an Application command or query.
3. MediatR dispatches to the handler.
4. Handler validates business rules through repositories and domain entities.
5. Infrastructure persists changes through EF Core and `IUnitOfWork`.
6. API returns a DTO or Problem Details response.

## Persistence

PostgreSQL is the target database through EF Core and Npgsql. The schema starts with:

- `users`
- `departments`
- `employees`
- `attendance_records`
- `payroll_runs`
- `payslips`

See `docs/database-schema.md` for the table-level schema.

## Security

Authentication uses JWT bearer tokens. Passwords are hashed with BCrypt. Role-based authorization should be enforced at the API layer and kept explicit per endpoint.

## Testing strategy

- Domain tests for entity behavior and value normalization.
- Application tests for command/query handlers and validations.
- API integration tests for Auth and protected workflows.
- Database integration tests for unique constraints and transactional behavior.
