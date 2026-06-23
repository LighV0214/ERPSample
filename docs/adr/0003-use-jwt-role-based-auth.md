# ADR 0003: Use JWT Role-Based Authentication

## Status

Accepted

## Context

The first backend is API-first and needs simple authentication for HR and payroll workflows.

## Decision

Use JWT bearer authentication and role-based authorization policies. Passwords are stored as BCrypt hashes.

## Consequences

The API can protect endpoints without server-side session storage. Token revocation and refresh tokens are out of scope for v1 and can be added later if needed.
