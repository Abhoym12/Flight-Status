# Flight Status Aggregation API

## Implementation Specification (`spec.md`)

**Version:** 1.0

---

# 1. Purpose

This document defines the complete implementation specification for the Flight Status Aggregation API.

It is the authoritative technical specification for the project.

The solution skeleton already exists. This specification describes **how the existing project must be implemented**.

If an implementation decision is not explicitly described here, prefer the simplest solution that is consistent with the architecture already defined.

The implementation must prioritize:

- readability
- maintainability
- deterministic behaviour
- clean separation of responsibilities
- production-quality code

---

# 2. Technology Stack

The implementation must use the following technology stack.

| Component            | Requirement                       |
| -------------------- | --------------------------------- |
| Language             | C#                                |
| Framework            | .NET 8                            |
| API Style            | ASP.NET Core Minimal API          |
| Testing              | xUnit                             |
| Mocking              | FakeItEasy                        |
| Dependency Injection | Built-in ASP.NET Core DI          |
| Data Source          | In-memory deterministic stub data |
| Persistence          | None                              |
| External APIs        | None                              |
| Authentication       | None                              |

Everything must execute completely offline.

---

# 3. Architectural Principles

The architecture has already been selected and must not change.

## 3.1 Overall Architecture

A simple layered architecture shall be used.

```text
Endpoint
      │
      ▼
FlightAggregatorService
      │
      ▼
IFlightStatusProvider
      │
      ├─────────────┐
      ▼             ▼
AeroTrack      QuickFlight
```

---

## 3.2 Responsibilities

### Endpoint

Responsible only for

- parameter binding
- validation
- calling the service
- returning HTTP responses

The endpoint must never contain business logic.

---

### Aggregator Service

Responsible only for

- orchestrating provider calls
- executing providers concurrently
- handling provider failures
- applying merge rules
- returning one unified result

The service must never know provider-specific status vocabularies.

---

### Providers

Responsible only for

- exposing deterministic stub data
- searching their own dataset
- translating provider-specific models
- returning a unified FlightStatusResult

Providers must never know another provider exists.

---

### Domain

Responsible only for shared contracts.

No business logic belongs in domain models.

---

# 4. Folder Structure

The existing folder structure must remain unchanged.

```text
flight-status/
│
├── README.md
├── spec.md
├── flight-status.sln
│
├── FlightStatus.Api/
│
│   ├── Domain/
│   │   ├── Enums/
│   │   ├── Models/
│   │   └── Interfaces/
│   │
│   ├── Services/
│   ├── Providers/
│   ├── Endpoints/
│   └── Program.cs
│
└── FlightStatus.Tests/
    ├── Builders/
    ├── Providers/
    ├── Services/
    └── Endpoints/
```

No additional projects shall be created.

No additional folders shall be introduced.

---

# 5. Domain Specification

## 5.1 FlightStatus

The unified status enum shall contain exactly five members.

- OnTime
- Delayed
- Cancelled
- Diverted
- Unknown

Unknown is a legitimate status.

Unknown must never be represented by null.

---

## 5.2 FlightStatusResult

This is the single response model used throughout the application.

Required properties:

- FlightNumber
- Date
- Status
- ScheduledDeparture
- ScheduledArrival
- ActualDeparture (nullable)
- ActualArrival (nullable)
- Terminal (nullable)
- Gate (nullable)
- DelayReason (nullable)
- LastUpdatedUtc
- Message (nullable)

The model shall use standard mutable auto-properties.

The model shall contain no methods.

---

## 5.3 IFlightStatusProvider

Every provider must implement one common interface.

The interface accepts

- flight number
- flight date

The interface returns

Task<FlightStatusResult?>

Returning null means

"The provider has no data."

Returning Unknown is not acceptable from providers.

Unknown is created only by the aggregation service.

---

# 6. Provider Specifications

Each provider owns

- raw models
- stub data
- lookup logic
- mapping logic

No mapping may exist outside providers.

---

## 6.1 AeroTrack

Represents a rich provider.

Raw model contains

- provider status
- scheduled departure
- scheduled arrival
- actual departure
- actual arrival
- terminal
- gate
- delay reason
- lastUpdatedUtc

Provider vocabulary may differ from the domain vocabulary.

Mapping to FlightStatus occurs inside AeroTrackProvider only.

---

## 6.2 QuickFlight

Represents a minimal provider.

Raw model contains

- provider status
- scheduled departure
- scheduled arrival
- lastUpdatedUtc

QuickFlight does not provide

- actual departure
- actual arrival
- gate
- terminal
- delay reason

Those fields must become null in FlightStatusResult.

---

# 7. Stub Data Requirements

Stub data must be deterministic.

Do not use

- random generation
- configuration files
- databases
- HTTP
- file system

Hardcode the dataset in json files.

The dataset must support all functional scenarios.

Required scenarios

- OnTime
- Delayed
- Cancelled
- Diverted
- Flight not found

Additional merge scenarios

- AeroTrack newer
- QuickFlight newer
- Equal timestamps
- AeroTrack only
- QuickFlight only

The same flight numbers shall always return the same data.

---

# 8. Mapping Rules

Provider mapping belongs exclusively inside providers.

Example responsibilities

AeroTrack

```
"ON_TIME"
↓

FlightStatus.OnTime
```

QuickFlight

```
"OK"
↓

FlightStatus.OnTime
```

No shared mapper classes.

No extension methods.

No helper utilities.

---

# 9. Aggregation Service

The FlightAggregatorService is the only business logic component.

Responsibilities

- invoke providers
- merge responses
- handle failures
- create Unknown responses

Nothing else.

---

## 9.1 Provider Invocation

All providers shall execute concurrently.

Use Task.WhenAll.

Never execute sequentially.

---

## 9.2 Merge Rules

When both providers return results

Compare

LastUpdatedUtc

Newest timestamp wins.

If timestamps are identical

Provider with more information wins.

---

If only one provider returns data

Return that result.

---

If both providers return null

Return

Status = Unknown

Populate Message.

---

If one provider throws

Treat that provider as unavailable.

Continue using remaining providers.

---

If both providers throw

Return Unknown.

Populate Message.

Never rethrow provider exceptions.

---

# 10. Request Lifecycle

```
HTTP Request
        │
        ▼
Endpoint
        │
Validation
        │
        ▼
Aggregator
        │
Task.WhenAll
        │
        ▼
Providers
        │
Mapping
        │
        ▼
Merge
        │
        ▼
FlightStatusResult
        │
        ▼
HTTP Response
```

---

# 11. API Specification

Endpoint

GET

```
/flights/status
```

Query parameters

```
flightNumber
date
```

Date format

```
yyyy-MM-dd
```

---

## Validation

Validate

- missing flightNumber
- empty flightNumber
- missing date
- invalid date
- invalid flight number format

Flight number format

Two or three uppercase letters

Followed by one to four digits.

Examples

Valid

```
BA123
AI456
AA1001
```

Invalid

```
123
AAAA123
abc123
BA
```

Return

400 Bad Request

for validation failures.

---

# 12. HTTP Responses

## Success

200 OK

Body

FlightStatusResult

---

## Invalid Request

400 Bad Request

Return descriptive validation message.

---

## Unknown Flight Status

Still return

200 OK

Body contains

Status = Unknown

---

## Unexpected Exceptions

Handled globally.

Return

500 Internal Server Error

with generic message.

---

# 13. Dependency Injection

Register

AeroTrackProvider

as

IFlightStatusProvider

Lifetime

Transient

---

Register

QuickFlightProvider

as

IFlightStatusProvider

Lifetime

Transient

---

Register

FlightAggregatorService

Lifetime

Transient

---

Inject

IEnumerable<IFlightStatusProvider>

Do not inject providers individually.

---

# 14. Error Handling

Provider

Must never swallow exceptions.

Aggregator

Must catch provider exceptions individually.

Unexpected application exceptions

Handled by global middleware.

Endpoint must not contain large try/catch blocks.

---

# 15. Testing Specification

## Provider Tests

Test

- every status mapping
- unknown flight
- nullable fields
- timestamps

Do not mock providers.

---

## Aggregator Tests

Use FakeItEasy.

Mock providers.

Test

- AeroTrack newer
- QuickFlight newer
- equal timestamps
- AeroTrack only
- QuickFlight only
- both null
- one throws
- both throw

Verify merge behaviour.

---

# 16. Builder Pattern Specification

Implement

FlightStatusResultBuilder

Provide

- sensible defaults
- fluent API
- Build()

Implement

ProviderResponseBuilder

Provide

- ForAeroTrack()
- ForQuickFlight()

Support fluent overrides.

Builders shall contain no assertions.

---

# 17. Coding Standards

The implementation shall

- use async/await
- enable nullable reference types
- use readonly dependencies
- use immutable models
- keep methods focused
- use meaningful names
- avoid duplicated code

---

# 18. Prohibited Patterns

The implementation shall NOT introduce

- Clean Architecture
- CQRS
- MediatR
- Repository Pattern
- Unit of Work
- AutoMapper
- FluentValidation
- Result<T>
- Response wrappers
- Infrastructure project
- Domain project
- Shared libraries
- Helper utilities
- Mapping libraries

The project shall remain intentionally simple.

---

# 19. Implementation Order

Implement components in the following order.

1. Domain
2. Provider Models
3. Providers
4. Provider Tests
5. FlightAggregatorService
6. Aggregator Tests
7. Endpoint
8. Program.cs
9. Endpoint Tests

This order minimizes rework and ensures each layer is built upon verified dependencies.

---

# 20. Definition of Done

The implementation is complete when all of the following are true.

- Solution builds without warnings or errors.
- All unit and integration tests pass.
- The API runs locally without external dependencies.
- Provider responses are deterministic.
- Merge rules behave exactly as specified.
- Validation returns the correct HTTP responses.
- Unknown status is returned only by the aggregation service.
- Providers remain isolated from each other.
- The architecture defined in this document has been followed without introducing additional abstractions.
