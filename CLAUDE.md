# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Build
dotnet build
dotnet build -c Release

# Run (in-memory, no Docker needed)
cd src/FieldServiceScheduling.API && dotnet run

# Run with SQL Server
docker compose up sqlserver -d
cd src/FieldServiceScheduling.API && ASPNETCORE_ENVIRONMENT=Production dotnet run

# Full stack in Docker
docker compose up --build

# Tests
dotnet test
dotnet test /p:CollectCoverage=true
```

Endpoints once running:
- OpenAPI spec: `https://localhost:<port>/openapi/v1.json`
- Health check: `https://localhost:<port>/health`

## Architecture

Clean Architecture (Hexagonal/Ports & Adapters) with strict dependency enforcement via **NetArchTest**.

**Dependency direction:** `API → Application → Domain ← Infrastructure`

- **Domain** (`FieldServiceScheduling.Domain`) — zero NuGet dependencies. Contains aggregates (`JobAssignment`, `Technician`), value objects (`TimeSlot`, `Address`, `JobAssignmentId`, `TechnicianId`), domain events, domain exceptions, and port interfaces (`IJobAssignmentRepository`, `ITechnicianRepository`, `ITechnicianAvailabilityChecker`, `ISchedulingEventPublisher`). `AggregateRoot` base class tracks domain events.

- **Application** (`FieldServiceScheduling.Application`) — orchestration only. MediatR-based Commands (`AssignTechnicianCommand`, `CompleteJobCommand`) and Queries (`GetJobAssignmentQuery`, `GetAllJobsQuery`). Handlers call domain methods and ports; never touch infrastructure directly.

- **Infrastructure** (`FieldServiceScheduling.Infrastructure`) — implements ports. Two adapters per repository port: `EfJobAssignmentRepository`/`EfTechnicianRepository` (EF Core + SQL Server) and `InMemoryJobAssignmentRepository`/`InMemoryTechnicianRepository` (for dev). `ServiceBusEventPublisherStub` logs events instead of publishing. `InfrastructureServiceCollectionExtensions` registers the correct adapter based on `UseInMemory` config flag.

- **API** (`FieldServiceScheduling.API`) — composition root. `Program.cs` wires DI, MediatR, OpenAPI, health checks, and auto-migration. Two controllers: `JobAssignmentsController`, `TechniciansController`.

- **Tests** (`FieldServiceScheduling.Tests`) — three categories:
  - Domain tests: pure logic, no mocks
  - Application tests: handler tests using Moq
  - Architecture tests: NetArchTest rules enforcing layer dependencies

## Key Design Rules

- **Domain entities have zero EF Core attributes** — all mapping is via `IEntityTypeConfiguration<T>` Fluent API in Infrastructure.
- **Domain events** are collected on aggregates during state mutations and published by handlers after the fact.
- **`UseInMemory: true`** in `appsettings.Development.json` skips Docker entirely for fast feedback.
- **Business rules live in the domain**, not in handlers or controllers. Handlers orchestrate; aggregates enforce invariants.

## Job Lifecycle

```
Unassigned → Assigned → InProgress → Completed
     ↓            ↓
  Cancelled   Cancelled
```

Business rules (enforced in `JobAssignment` aggregate): can only assign to Unassigned/Assigned jobs; can only start Assigned jobs; can only complete InProgress jobs; technician availability is checked via `ITechnicianAvailabilityChecker` port before assignment.
