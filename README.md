# Field Service Scheduling

A .NET 10 reference implementation of **Clean Architecture (Hexagonal / Ports & Adapters)** for a field service scheduling domain — modelled after dispatching systems like ServiceTitan.

---

## Architecture Overview

```
┌──────────────────────────────────────────────────────────────┐
│                         API Layer                            │
│   ASP.NET Core Controllers  ·  Program.cs (composition root)│
└────────────────────────┬─────────────────────────────────────┘
                         │ depends on ↓
┌────────────────────────▼─────────────────────────────────────┐
│                    Application Layer                          │
│   MediatR Commands / Queries / Handlers                       │
│   (orchestrates domain, calls ports)                          │
└────────────────────────┬─────────────────────────────────────┘
                         │ depends on ↓
┌────────────────────────▼─────────────────────────────────────┐
│                      Domain Layer                             │
│   Aggregates · Value Objects · Domain Events                  │
│   Ports (interfaces) — zero infrastructure dependencies       │
└──────────────────────────────────────────────────────────────┘
                         ▲
          implements ports│
┌────────────────────────┴─────────────────────────────────────┐
│                  Infrastructure Layer                         │
│   EF Core (SQL Server)  ·  In-Memory adapters                 │
│   Service Bus stub  ·  DI extension methods                   │
└──────────────────────────────────────────────────────────────┘
```

### Dependency Rule
- **Domain** → nothing (no NuGet dependencies beyond BCL)
- **Application** → Domain only
- **Infrastructure** → Domain + Application (implements ports)
- **API** → Application + Infrastructure (composition root only)

This is enforced by architecture tests using **NetArchTest**.

---

## Project Structure

```
FieldServiceScheduling/
├── src/
│   ├── FieldServiceScheduling.Domain/
│   │   ├── Aggregates/        JobAssignment, Technician
│   │   ├── ValueObjects/      TimeSlot, Address, JobAssignmentId, TechnicianId
│   │   ├── Events/            TechnicianAssignedToJob, JobCompleted
│   │   ├── Ports/             IJobAssignmentRepository, ITechnicianAvailabilityChecker,
│   │   │                      ISchedulingEventPublisher, ITechnicianRepository
│   │   ├── Enums/             JobStatus, TechnicianStatus
│   │   ├── Exceptions/        DomainException hierarchy
│   │   └── Common/            AggregateRoot, DomainEvent
│   │
│   ├── FieldServiceScheduling.Application/
│   │   ├── Commands/          AssignTechnicianCommand, CompleteJobCommand (+ handlers)
│   │   └── Queries/           GetJobAssignmentQuery, GetAllJobsQuery (+ handlers)
│   │
│   ├── FieldServiceScheduling.Infrastructure/
│   │   ├── Persistence/       FieldServiceDbContext, EF entity configs, EF repositories
│   │   ├── Adapters/
│   │   │   ├── InMemory/      InMemoryJobAssignmentRepository, InMemoryAvailabilityChecker…
│   │   │   └── ServiceBus/    ServiceBusEventPublisherStub
│   │   └── DependencyInjection/
│   │
│   └── FieldServiceScheduling.API/
│       ├── Controllers/       JobAssignmentsController, TechniciansController
│       ├── Program.cs         (composition root)
│       └── Dockerfile
│
├── tests/
│   └── FieldServiceScheduling.Tests/
│       ├── Domain/            Pure domain unit tests (no mocks)
│       ├── Application/       Handler tests (Moq)
│       └── Architecture/      NetArchTest dependency-rule enforcement
│
├── docker-compose.yml
├── Directory.Build.props
└── FieldServiceScheduling.sln
```

---

## Domain Concepts

| Concept | Description |
|---------|-------------|
| `JobAssignment` | Aggregate root: a job with a service address, time slot, and status lifecycle |
| `Technician` | Aggregate root: a field technician with skills and availability status |
| `TimeSlot` | Value object: immutable start/end window; enforces `end > start` and provides `Overlaps()` |
| `Address` | Value object: structured service location |
| `TechnicianAssignedToJob` | Domain event raised when a technician is dispatched |
| `JobCompleted` | Domain event raised when a job is marked complete |

### Job lifecycle
```
Unassigned → Assigned → InProgress → Completed
                ↓            ↓
             Cancelled    Cancelled
```

---

## Running Locally

### Option 1 — In-Memory (fastest, no SQL Server needed)

```bash
cd src/FieldServiceScheduling.API
dotnet run
```

`appsettings.Development.json` sets `"UseInMemory": true`, so no database is required.

Browse the OpenAPI spec: `https://localhost:<port>/openapi/v1.json`
Health check: `https://localhost:<port>/health`

### Option 2 — SQL Server via Docker Compose

```bash
# Start SQL Server
docker compose up sqlserver -d

# Run API (reads connection string from appsettings.json)
cd src/FieldServiceScheduling.API
ASPNETCORE_ENVIRONMENT=Production dotnet run
```

### Option 3 — Full stack in Docker

```bash
docker compose up --build
```

API: `http://localhost:8080`
Health: `http://localhost:8080/health`

---

## Running Tests

```bash
dotnet test
```

25 tests across three categories:
- **Domain** — pure logic, zero mocks
- **Application** — handler tests using Moq
- **Architecture** — NetArchTest rules verifying the dependency graph

---

## Key Design Decisions

**No EF Core attributes on domain entities.** All mapping is done via Fluent API in `IEntityTypeConfiguration<T>` classes. Domain entities remain pure C# objects with no infrastructure leakage.

**Ports defined in Domain, not Application.** Following Hexagonal Architecture strictly — the domain defines the contracts it needs; infrastructure implements them.

**`UseInMemory` flag.** A configuration flag in Development lets you run the full API with singleton in-memory repositories — useful for fast local iteration and smoke testing without Docker.

**Service Bus stub.** `ServiceBusEventPublisherStub` logs events instead of actually publishing them. Replace the body with Azure Service Bus / RabbitMQ SDK calls and re-bind the DI registration in `InfrastructureServiceCollectionExtensions`.

**`ITechnicianAvailabilityChecker` as a separate port.** In production this would call an external scheduling service or calendar API. The in-memory implementation simply scans existing job assignments for overlapping time slots.
