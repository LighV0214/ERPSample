# ADR 0001: Use Clean Architecture Layers

## Status

Accepted

## Context

ERPSample needs to grow from Auth into Employee, Attendance, Payroll, and Reporting without coupling HTTP, persistence, and business rules too tightly.

## Decision

Keep the current layered solution:

- Api for HTTP and framework concerns.
- Application for use cases and interfaces.
- Domain for business entities and enums.
- Infrastructure for EF Core, repositories, JWT, hashing, and external services.

## Consequences

Business workflows stay testable without ASP.NET Core or EF Core. The tradeoff is more files per feature, which is acceptable for an ERP-style backend.
