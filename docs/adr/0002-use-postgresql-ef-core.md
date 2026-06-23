# ADR 0002: Use PostgreSQL With EF Core

## Status

Accepted

## Context

The platform needs relational constraints, transactions, indexes, and a clear schema for HR and payroll data.

## Decision

Use PostgreSQL as the database and EF Core with Npgsql as the persistence technology.

## Consequences

The team can model constraints directly through EF Core and migrations. PostgreSQL-specific behavior should remain inside Infrastructure so Application and Domain stay database-agnostic.
