# Flight Status Prompt Archive

## Decisions Taken

- The implementation was divided into small, well-defined phases, with each phase driven by a robust, self-contained prompt. Each prompt explicitly defined the scope, constraints, acceptance criteria, files that could be modified, and a stop condition.
- Keep the backend as a small .NET 8 Minimal API with a simple endpoint, aggregation service, provider abstraction, and deterministic provider stubs.
- Avoid unnecessary projects, Clean Architecture layers, CQRS, MediatR, AutoMapper, external APIs, authentication, persistence, or real flight data integrations.
- Use xUnit and FakeItEasy for backend tests, with builders for readable test data setup.
- Keep provider-specific mapping inside each provider and keep providers isolated from each other.
- Execute provider calls concurrently and let the aggregation service own merge behavior, provider failure handling, and Unknown fallback creation.
- Keep the frontend as a small React application using functional components, local state, a custom hook for async state, a dedicated API layer, reusable presentational components, CSS Modules, and global design tokens.
- Build the frontend incrementally by scope: scaffold, layout, SearchForm, StatusBadge, FlightCard, formatters, API layer, hook, app wiring, loading, error UI, and visual polish.

## Architecture Prompts Supplied In Chat

### Backend Architecture Review

````text
Act as a .Net Software Architect having 10+ years of experience of building .Net applications  conducting an architecture review.

Based on the following functional requirements:
### 1. Functional Requirements
You need to aggregate flight data from two different providers.
Both providers return a `lastUpdatedUtc` timestamp, but they use different status vocabularies and detail levels.
**Providers:**
*   **AeroTrack:** Returns full details (status, scheduled & actual times, terminal, gate, delay reason).
*   **QuickFlight:** Returns minimal details (status and scheduled times only).
**Unified Status Model:**
You must normalize the provider-specific statuses into the following unified `enum`:
*   `OnTime`: Departure or arrival within 15 minutes of schedule.
*   `Delayed`: Departure or arrival pushed beyond 15 minutes.
*   `Cancelled`: Flight will not operate.
*   `Diverted`: Flight landed at a different airport.
*   `Unknown`: No usable status returned by either provider.
**Merge Rules:**
*   If both providers return a result, prefer the one with the more recent `lastUpdatedUtc`.
*   If only one provider responds, use that provider's result.
*   If neither responds (or both fail), return an `Unknown` status with a clear error/informational message.
### 2. API Contract & Architecture
*   **Endpoint:** `GET /flights/status?flightNumber={code}&date={yyyy-MM-dd}`
*   **Validation:** Return an HTTP 400 Bad Request if `flightNumber` or `date` is missing or invalid.
*   **Execution:** The API must query both provider stubs, normalize their responses, apply the merge rules, and return a unified `FlightStatusResult`.
*   **Design Pattern:** Create an `IFlightStatusProvider` interface. Implement two separate stub classes for AeroTrack and QuickFlight, and inject them into the Minimal API via Dependency Injection.
*   **Stub Behavior:** The stubs must be completely deterministic (e.g., hardcoded data or logic based on specific flight numbers) and must comprehensively cover all status scenarios (OnTime, Delayed, Cancelled, Diverted, missing data).
### 3. Scope & Constraints
*   **Offline Only:** Do NOT use real flight APIs, credentials, authentication, or external databases/persistence. Everything must run fully offline on a local machine.
*   **Tech Stack:** .NET 8+ Minimal API (C#).
*   **Testing:** xUnit with `FakeItEasy`. You must use the Builder Pattern for generating test data.
### 4. Required Folder & Output Structure
Organize your response to reflect the following high-level folder structure:
```text
flight-status/
├── README.md               # Setup instructions, run steps, and architectural assumptions
├── spec.md                 # Data models and interface contracts
├── FlightStatus.Api/       # The .NET 8 Minimal API source code
└── FlightStatus.Tests/     # xUnit test project

* Make sure the solution is structured, extensible, and properly abstracted


Recommend the most appropriate backend architecture for this project.

In your response:
1. Explain the reasoning behind your recommendation.
2. Describe the responsibilities of each architectural layer or component.
3. Explain why this architecture is preferable for this scope.
4. Mention any trade-offs or limitations.
5. Do not suggest folder structures or project structures yet.
6. Do not generate code.
Keep the response focused on architecture analysis only.
````

Decision taken: the backend architecture stayed simple and responsibility-focused, with an endpoint layer, aggregation service, provider abstraction, and provider implementations.

### Backend Folder Structure

```text
Thanks for the architecture review. I agree with keeping the solution simple while separating the different responsibilities.
Based on the architecture you recommended, I'd now like to design the backend project structure before writing any code.
Please suggest an appropriate folder structure for the backend project.
While doing so:
- Keep the project suitable for a small .NET 8 Minimal API application.
- Follow common .NET project conventions.
- Avoid creating folders or layers that don't add much value for this project.
- Keep the structure easy to understand for someone reviewing the code.
For each top-level folder, explain:
- Why the folder exists.
- What kind of files should go into it.
- What should not go into it.
At this stage, don't generate any code or class implementations.
I only want to finalise the backend folder structure first.
```

Decision taken: the backend project structure remained compact and conventional.

### Backend Implementation Blueprint

```text
The project structure has already been created.
Do not write any code in this response.
I want you to act as a senior .NET architect and produce a detailed implementation plan for the application.
The goal is to think through the design before writing any code.
Your response should explain how every component should be implemented, the responsibilities of each class, and how they interact.
Assume this is a .NET 8 Minimal API application using xUnit and FakeItEasy.
Important Rules

* Do NOT generate code.
* Do NOT generate pseudocode.
* Do NOT write C# snippets.
* Explain the implementation only.
* Be concrete and detailed.
* If multiple approaches exist, recommend one and explain why.
* Keep the architecture simple. Do not introduce unnecessary patterns.

Explain the implementation of each component
For every file in the project explain:

* Its responsibility
* What it should contain
* What it should not contain
* Which classes it collaborates with
* Which classes depend on it
* Whether it should contain state or remain stateless
* Any design decisions that should be followed while implementing it

Cover every file in the project:

* Program.cs
* FlightStatusEndpoint
* FlightAggregatorService
* IFlightStatusProvider
* FlightStatusResult
* FlightStatus enum
* AeroTrackProvider
* AeroTrackModels
* QuickFlightProvider
* QuickFlightModels

Also explain the purpose of every test class and every builder class.
Explain the complete request flow
Walk through what happens when a request reaches:
`GET /flight-status`
Describe the complete lifecycle from:

1. Request reaches the endpoint
2. Validation
3. Service invocation
4. Provider execution
5. Mapping
6. Merge
7. Error handling
8. Response creation

Explain every step in order.
Explain the provider implementations
Explain:

* How each provider should expose its stubbed data
* How the provider should search for a flight
* How provider-specific models should be converted into the shared domain model
* Which layer owns the mapping logic
* What should happen when a flight is not found
* What should happen if a provider throws an exception
* Why providers should remain isolated from each other

Explain the aggregation logic
Provide a precise explanation of how the aggregation service should work.
Include:

* Why providers should execute concurrently
* How concurrency should be achieved
* How provider failures should be handled
* How partial success should work
* How the most recent status is determined
* What happens when timestamps are identical
* What happens when neither provider returns data
* What the service should return in every scenario

Do not describe code.
Describe the algorithm and reasoning.
Explain validation
Describe:

* What validation belongs in the endpoint
* What validation belongs in the service
* What should never be validated inside providers

Include invalid flight numbers, missing parameters and invalid dates.
Explain error handling
Describe:

* Expected errors
* Unexpected errors
* Provider failures
* Invalid input
* Empty results

Explain which layer should handle each type of error.
Explain dependency injection
Describe:

* Which services should be registered
* Service lifetimes (Singleton, Scoped or Transient)
* Why each lifetime is appropriate

Explain testing strategy
For every test class explain:

* What should be tested
* What should be mocked
* What should not be mocked
* Which scenarios should exist
* Edge cases
* Failure cases
* Happy paths

Explain builder classes
Describe exactly how each builder should work.
Explain:

* Default values
* Fluent methods
* Override behaviour
* Why builders improve readability

Do not generate builder code.
Explain the implementation order
Recommend the order in which the application should be implemented.
For example:

1. Domain
2. Providers
3. Service
4. Endpoint
5. Tests

Explain why this order minimizes rework.
Final Deliverable
Produce a complete implementation blueprint that another developer could follow to implement the project step by step without making architectural decisions.
Do not write any code.
Only explain the implementation in detail.
```

Decision taken: the implementation plan emphasized deterministic provider behavior, provider-owned mapping, endpoint validation, aggregation merge rules, and focused test builders.

### Frontend Architecture

```text
You are acting as a Senior React Frontend Architect.
Your task is NOT to implement the frontend yet.
First, design the frontend architecture for a small Flight Status application that consumes an existing .NET Minimal API.
## Functional Requirements
The frontend must provide:
- A search form containing:
  - Flight Number
  - Flight Date
- A Search button
- Display the returned flight information
- A result card with status colour coding:
  - Green → OnTime
  - Amber → Delayed
  - Red → Cancelled
  - Red → Diverted
  - Grey → Unknown
- AeroTrack-specific fields:
  - Gate
  - Terminal
  - Delay Reason
  These should only be displayed when they are present in the API response.
- A clear error state when:
  - the API request fails
  - the server is unavailable
  - unexpected errors occur
## Non-functional Requirements
The application should:
- Use React (latest stable version)
- Use functional components
- Use hooks
- Keep the architecture simple and maintainable
- Avoid unnecessary abstractions
- Be easy to extend
- Follow clean component separation
- Be suitable for a small production application
## UI Expectations
Design a clean, modern interface with an airline/travel-inspired aesthetic.
The UI should feel polished without being excessive.
Suggestions:
- centered responsive layout
- card-based design
- generous spacing
- modern typography
- subtle shadows
- rounded corners
- smooth hover/focus transitions
- loading indicator during search
- disabled search button while loading
- mobile responsive
Avoid animations that distract from usability.
## Architecture Decisions
Recommend:
- project folder structure
- component hierarchy
- state management approach
- API layer organisation
- styling approach
- reusable components
- error handling strategy
- loading state handling
Do NOT introduce Redux, Context, Zustand or other state libraries unless there is a strong justification.
Keep state local if possible.
## API Assumptions
Assume an existing backend endpoint similar to:
GET /flight-status?flightNumber=AA101&date=2026-07-24
The API returns data similar to:
{
    "flightNumber": "...",
    "status": "...",
    "scheduledDeparture": "...",
    "scheduledArrival": "...",
    "provider": "...",
    "gate": "...",
    "terminal": "...",
    "delayReason": "..."
}
## Deliverables
Do NOT generate code.
Instead provide:
1. Overall architecture
2. Folder structure
3. Component hierarchy
4. Responsibility of each component
5. State management strategy
6. API communication strategy
7. Styling approach
8. Responsive design considerations
9. Error handling strategy
10. Loading strategy
11. Future extensibility considerations
Where there are multiple reasonable approaches, recommend one and explain why.
Keep the architecture pragmatic and avoid overengineering.
```

Decision taken: the frontend architecture used functional React components, local state, a custom async hook, a dedicated API module, CSS Modules, and global design tokens.

## Backend Build Prompts to Copilot

### Copilot Prompt 1

````text
You are an experienced .NET 8 software engineer.

Your task is to create **only the project structure and boilerplate** for a .NET 8 solution. Do **not** implement the business logic yet.

Follow these instructions exactly.

## Goal

Create a .NET 8 solution named **flight-status** with the exact folder and file structure described below.

The objective is to scaffold a clean solution that will later be implemented step by step.

## Rules

1. Use **.NET 8**.
2. Use **Minimal APIs**.
3. Create **only two projects**:

- FlightStatus.Api
- FlightStatus.Tests
4. Do **NOT** create any additional projects such as:

- FlightStatus.Core
- FlightStatus.Domain
- FlightStatus.Infrastructure
- Shared libraries
5. The solution must compile after creation.
6. Do not install unnecessary NuGet packages.
7. Only include the packages required for:

- xUnit
- FakeItEasy
- Minimal API testing (when applicable)
8. Do not write the application logic.
9. Every class should contain only enough code to compile.
10. If a method is required, leave it with `throw new NotImplementedException();` or a minimal placeholder implementation.
11. Keep namespaces consistent with the folder structure.

---

# Solution Structure

```text
flight-status/
├── README.md
├── spec.md
├── flight-status.sln
├── FlightStatus.Api/
└── FlightStatus.Tests/
```

---

# FlightStatus.Api Structure

```text
FlightStatus.Api/
├── FlightStatus.Api.csproj
├── Program.cs
├── Domain/
│   ├── Enums/
│   │   └── FlightStatus.cs
│   ├── Models/
│   │   └── FlightStatusResult.cs
│   └── Interfaces/
│       └── IFlightStatusProvider.cs
├── Services/
│   └── FlightAggregatorService.cs
├── Providers/
│   ├── AeroTrack/
│   │   ├── AeroTrackProvider.cs
│   │   └── AeroTrackModels.cs
│   └── QuickFlight/
│       ├── QuickFlightProvider.cs
│       └── QuickFlightModels.cs
└── Endpoints/
    └── FlightStatusEndpoint.cs
```

---

# FlightStatus.Tests Structure

```text
FlightStatus.Tests/
├── FlightStatus.Tests.csproj
├── Builders/
│   ├── FlightStatusResultBuilder.cs
│   └── ProviderResponseBuilder.cs
├── Providers/
│   ├── AeroTrackProviderTests.cs
│   └── QuickFlightProviderTests.cs
├── Services/
│   └── FlightAggregatorServiceTests.cs
└── Endpoints/
    └── FlightStatusEndpointTests.cs
```
---

# Expectations for Each File

## Program.cs

Create a standard .NET 8 Minimal API entry point.

Include:

- service registration section
- endpoint registration section
- app.Run()

Do not implement application logic.

---

## Domain/Enums/FlightStatus.cs

Create a placeholder enum.

Only define the enum.

No business logic.

---

## Domain/Models/FlightStatusResult.cs

Create the model class.

Only define the properties.

No methods.

---

## Domain/Interfaces/IFlightStatusProvider.cs

Create the provider interface.

Only declare the method signature.

No implementation.

---

## Services/FlightAggregatorService.cs

Create the class.

Inject dependencies through the constructor if needed.

Methods should only throw `NotImplementedException()`.

---

## Providers

Create two provider folders:

### AeroTrack

- AeroTrackProvider.cs
- AeroTrackModels.cs

### QuickFlight

- QuickFlightProvider.cs
- QuickFlightModels.cs

Provider classes should implement `IFlightStatusProvider`.

No provider logic.

Provider model files should contain only placeholder model classes.

---

## Endpoints/FlightStatusEndpoint.cs

Create a static endpoint registration class suitable for Minimal APIs.

Register a placeholder endpoint.

Do not implement request handling logic.

---

# Test Project

Use

- xUnit
- FakeItEasy

Reference the API project.

Mirror the source folder structure exactly.

---

## Builders

Create builder classes with fluent method placeholders.

Methods may throw `NotImplementedException()`.

No actual builder logic yet.

---

## Test Classes

Create empty xUnit test classes containing placeholder test methods.

No assertions are necessary yet.

---

# Additional Requirements

The scaffold should follow normal .NET conventions.

The generated solution should:

- build successfully
- contain correct namespaces
- have project references configured correctly
- compile without errors

---

# Do NOT

Do NOT:

- implement business logic
- implement aggregation logic
- implement provider logic
- implement validation
- implement HTTP handlers
- create DTO mapping
- create extension methods
- create utility classes
- create helper classes
- create additional folders
- create additional projects
- introduce Clean Architecture layers
- introduce CQRS
- introduce MediatR
- introduce AutoMapper
- introduce dependency injection extensions
- introduce logging
- introduce configuration files beyond the default ones generated by .NET

---

# Output

Create the entire scaffold with the exact folder structure shown above.

All files should exist.

All code should compile.

Business logic will be implemented later in separate prompts.
````

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 2

```text
The project skeleton has already been created.

There is a spec.md file in the repository root.

Treat spec.md as the ONLY implementation specification.

Do not redesign the architecture.
Do not introduce additional abstractions.
Do not create new projects.
Do not rename files.
Do not create helper libraries.
Do not introduce patterns not described in spec.md.

Your task is to implement ONLY the foundational layer.

==========================
Scope
==========================

Implement ONLY these files.

FlightStatus.Api

- Domain/Enums/FlightStatus.cs
- Domain/Models/FlightStatusResult.cs
- Domain/Interfaces/IFlightStatusProvider.cs

Do not modify any other files unless required for compilation.

==========================
Requirements
==========================

Read #file:spec.md completely before making any changes.

Implement exactly as specified.

FlightStatus

- Exactly five enum values
- No methods
- No attributes
- No extension methods

FlightStatusResult

- Immutable
- Nullable reference types enabled
- Use init-only properties
- Exactly the properties described in spec.md
- No methods
- No validation
- No mapping logic

IFlightStatusProvider

- Asynchronous
- Returns Task<FlightStatusResult?>
- Accepts flight number and date
- Returning null means "provider has no data"

Do not create additional interfaces.

==========================
Quality Requirements
==========================

The code must

- compile
- follow .NET naming conventions
- use nullable reference types
- have XML documentation only if the project already uses it
- contain no TODO comments
- contain no placeholder implementations

==========================
Constraints
==========================

Do not implement

- Providers
- Services
- Endpoint
- Tests
- Dependency Injection
- Program.cs

Implement only the files listed above.

When finished

1. Ensure the solution builds.
2. Report which files were modified.
3. Stop.
```

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 3

```text
The project skeleton has already been created.

Phase 1 (Domain layer) has already been completed.

There is a #file:spec.md file in the repository root.

Treat spec.md as the ONLY implementation specification.

Read spec.md before making any code changes.

Do not redesign the architecture.

Do not introduce additional abstractions.

Do not create helper classes.

Do not create utility classes.

Do not modify any files outside the scope of this task unless required for compilation.

==================================
Scope
==================================

Implement ONLY these files.

FlightStatus.Api

Providers/

    AeroTrack/
        AeroTrackModels.cs

    QuickFlight/
        QuickFlightModels.cs

==================================
Objective
==================================

This phase ONLY defines the provider-specific raw data models.

DO NOT implement provider lookup logic.

DO NOT implement mapping.

DO NOT implement services.

DO NOT implement endpoints.

DO NOT implement dependency injection.

DO NOT implement tests.

==================================
AeroTrackModels
==================================

Implement provider-specific raw models representing AeroTrack's response.

These are NOT domain models.

They MUST NOT reference

- FlightStatus enum
- FlightStatusResult

The raw model should represent AeroTrack's contract exactly.

Include fields for

- FlightNumber
- FlightDate
- ProviderStatus (string)
- ScheduledDeparture
- ScheduledArrival
- ActualDeparture
- ActualArrival
- Terminal
- Gate
- DelayReason
- LastUpdatedUtc

Choose appropriate .NET types.

Actual times should support null values.

Terminal, Gate and DelayReason should support null values.

The model should contain

- properties only

No methods.

No mapping.

No validation.

No constructors beyond what is required for immutable initialization.

==================================
QuickFlightModels
==================================

Implement provider-specific raw models representing QuickFlight's response.

These models MUST remain independent of AeroTrack.

Include

- FlightNumber
- FlightDate
- ProviderStatus
- ScheduledDeparture
- ScheduledArrival
- LastUpdatedUtc

Do NOT include

- ActualDeparture
- ActualArrival
- Gate
- Terminal
- DelayReason

Those fields do not exist in QuickFlight.

No methods.

No mapping.

No validation.

==================================
Coding Requirements
==================================

Models should

- be immutable
- use init-only properties
- enable nullable reference types
- follow .NET naming conventions

Use DateOnly for flight dates if the Domain layer uses DateOnly.

Use DateTimeOffset or DateTime consistently with the Domain model for timestamps.

Maintain consistency with FlightStatusResult.

==================================
Important Constraints
==================================

DO NOT

- add enums
- add interfaces
- add base classes
- create shared provider models
- introduce inheritance
- introduce records unless consistent with the existing Domain implementation
- create mapper classes
- create extension methods
- create builders

Each provider owns its own raw model.

The models are intentionally duplicated because they represent two different external systems.

==================================
Verification
==================================

Before finishing

Verify

- models compile
- namespaces are correct
- nullable warnings are resolved
- no references to FlightStatus exist
- no references to FlightStatusResult exist

==================================
Output
==================================

Modify only

- AeroTrackModels.cs
- QuickFlightModels.cs

After implementation

1. Verify the solution builds.
2. Report which files were modified.
3. Stop.

Do not continue to implementing providers.
```

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 4

```text
The project skeleton has already been created.

Phase 1 (Domain) has been completed.

Phase 2 (Provider Models) has been completed.

There is a #file:spec.md file in the repository root.

Treat spec.md as the ONLY implementation specification.

Read spec.md completely before making changes.

Do not redesign the architecture.

Do not modify previously completed files unless absolutely required for compilation.

=========================================================
Scope
=========================================================

Implement ONLY the following files.

FlightStatus.Api

Providers/

    AeroTrack/
        AeroTrackProvider.cs

    QuickFlight/
        QuickFlightProvider.cs

Do not modify any other source files.

Do not implement tests.

Do not implement services.

Do not implement endpoints.

Do not modify Program.cs.

=========================================================
Objective
=========================================================

Implement two deterministic provider stubs that implement IFlightStatusProvider.

Each provider is responsible for

- owning its own stub data
- looking up flights
- mapping provider-specific status values
- returning FlightStatusResult
- returning null when a flight does not exist

Nothing else.

=========================================================
Provider Responsibilities
=========================================================

Each provider must

- ✓ Implement `IFlightStatusProvider`
- ✓ Own its own in-memory stub dataset
- ✓ Search only its own dataset
- ✓ Map provider-specific models to `FlightStatusResult`
- ✓ Translate provider-specific status strings into `FlightStatus`
- ✓ Return `null` when a flight is not found

Providers must **NOT**

- ✗ Know another provider exists
- ✗ Perform merge logic
- ✗ Validate input
- ✗ Catch exceptions only to suppress them
- ✗ Reference `FlightAggregatorService`
- ✗ Contain HTTP logic

---

## Stub Data

Use deterministic in-memory data only.

**Do NOT**

- Read files
- Read JSON
- Use configuration
- Use a database
- Call APIs
- Generate random values

Hardcode the data.

The dataset **MUST** support every scenario described in `spec.md`.

Include flights that represent:

- OnTime
- Delayed
- Cancelled
- Diverted
- Flight not found

Also include merge scenarios.

### Scenario A

Both providers contain the flight.

`AeroTrack.LastUpdatedUtc` is newer.

### Scenario B

Both providers contain the flight.

`QuickFlight.LastUpdatedUtc` is newer.

### Scenario C

Both providers contain the flight.

`LastUpdatedUtc` values are identical.

### Scenario D

Flight exists only in AeroTrack.

### Scenario E

Flight exists only in QuickFlight.

Use realistic values.

Keep flight numbers consistent across both providers where required.

=========================================================
Lookup Behaviour
=========================================================

Lookup must be deterministic.

Search using

- flight number
- date

Return

FlightStatusResult

when found.

Return

null

when no matching flight exists.

Lookup should be case-insensitive.

Do not throw when a flight is missing.

=========================================================
Mapping
=========================================================

Each provider owns its own mapping.

No shared mapping.

No helper classes.

No extension methods.

Translate provider status strings into the unified FlightStatus enum.

Populate FlightStatusResult exactly as defined in spec.md.

=========================================================
AeroTrack Mapping
=========================================================

Populate every available field.

Including

- actual departure
- actual arrival
- gate
- terminal
- delay reason

These values exist in AeroTrack.

=========================================================
QuickFlight Mapping
=========================================================

QuickFlight does not provide

- actual departure
- actual arrival
- gate
- terminal
- delay reason

These properties MUST be explicitly set to null in FlightStatusResult.

Do not invent values.

Do not use empty strings.

Do not use DateTime.MinValue.

=========================================================
Implementation Style
=========================================================

Use simple readable code.

Keep mapping inside private methods.

Keep lookup inside private methods where appropriate.

Avoid duplicated mapping code.

Avoid magic strings where practical.

Do not over-engineer.

Do not introduce abstractions.

=========================================================
Coding Standards
=========================================================

Use

- async/await
- nullable reference types
- readonly fields where appropriate
- private helper methods only if they improve readability

Do not introduce

- Mapper classes
- Factory classes
- Strategy pattern
- Repository pattern
- Utility classes

=========================================================
Verification
=========================================================

Before finishing, verify:

- ✓ Both providers implement `IFlightStatusProvider`
- ✓ Namespaces are correct
- ✓ Nullable warnings are resolved
- ✓ Lookup is deterministic
- ✓ All provider mappings compile
- ✓ Providers remain completely isolated
- ✓ No merge logic exists
- ✓ No endpoint logic exists

=========================================================
Output
=========================================================

Modify ONLY

- AeroTrackProvider.cs
- QuickFlightProvider.cs

When complete

1. Build the solution.

2. Fix any compile errors.

3. Report which files were modified.

4. Stop.

Do not continue to FlightAggregatorService.
```

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 5

```text
The provider implementations have already been completed.

I want to refactor ONLY how the provider stub data is stored.

The application architecture remains unchanged.

Read #file:spec.md before making any changes.

Do not redesign the solution.

Do not introduce additional abstractions.

Do not modify any files outside the scope described below.

==========================================================
Objective
==========================================================

Provider stub data must no longer be hardcoded inside the provider classes.

Instead, move all deterministic stub data into JSON files located under a shared

Providers/Data/

folder.

The providers must read those JSON files once during construction, deserialize them into the provider-specific models, cache the results in memory, and perform lookups against the cached collection.

This remains completely offline and deterministic.

==========================================================
Target Folder Structure
==========================================================

The project should become

FlightStatus.Api/

Providers/

    AeroTrack/
        AeroTrackProvider.cs
        AeroTrackModels.cs

    QuickFlight/
        QuickFlightProvider.cs
        QuickFlightModels.cs

    Data/
        AeroTrackData.json
        QuickFlightData.json

No other folders should be introduced.

==========================================================
Scope
==========================================================

Modify ONLY

FlightStatus.Api/

Providers/

    AeroTrack/
        AeroTrackProvider.cs

    QuickFlight/
        QuickFlightProvider.cs

    Data/
        AeroTrackData.json

    Data/
        QuickFlightData.json

Modify

FlightStatus.Api.csproj

only if required to copy the JSON files to the output directory.

Do not modify any other files.

==========================================================
JSON Requirements
==========================================================

Create one JSON file per provider.

Providers/Data/AeroTrackData.json

contains AeroTrack raw model objects.

Providers/Data/QuickFlightData.json

contains QuickFlight raw model objects.

The JSON structure must deserialize directly into the existing provider model classes.

Do NOT introduce DTOs solely for JSON parsing.

==========================================================
Provider Behaviour
==========================================================

Each provider shall

1.

Load its JSON file during construction.

2.

Deserialize using System.Text.Json.

3.

Store the result in a private readonly in-memory collection.

4.

Perform every lookup against that cached collection.

The JSON file must NOT be read on every request.

The provider constructor is the only place where the file should be read.

==========================================================
Path Resolution
==========================================================

The provider should determine the JSON file path using a simple maintainable approach.

Use a single private constant or readonly field representing the relative path.

Do not scatter path strings throughout the class.

Do not inject

- IConfiguration
- IWebHostEnvironment
- IHostEnvironment

Do not use the Options pattern.

Keep the solution simple.

==========================================================
Serialization
==========================================================

Use

System.Text.Json

Do not use

Newtonsoft.Json.

Use serializer options only when necessary.

==========================================================
Project Configuration
==========================================================

Update FlightStatus.Api.csproj if necessary.

Ensure

Providers/Data/AeroTrackData.json

and

Providers/Data/QuickFlightData.json

are copied to the output directory during build.

Use the standard SDK content item approach.

Do not embed the resources.

==========================================================
Dataset
==========================================================

Move the existing deterministic stub dataset into the JSON files.

Preserve every existing scenario.

The datasets must still include:

- ✓ OnTime
- ✓ Delayed
- ✓ Cancelled
- ✓ Diverted
- ✓ Flight not found
- ✓ AeroTrack newer
- ✓ QuickFlight newer
- ✓ Equal timestamps
- ✓ Flight exists only in AeroTrack
- ✓ Flight exists only in QuickFlight

Do not change the data.

Only change where it is stored.

==========================================================
Do NOT
==========================================================

Do not

- modify provider mapping
- modify lookup behaviour
- modify interface contracts
- modify domain models
- modify services
- modify endpoints
- create repositories
- create configuration services
- introduce dependency injection
- introduce helper classes
- introduce utility classes
- introduce file reader abstractions

Only move the stub data from C# into JSON.

==========================================================
Verification
==========================================================

Before finishing, verify:

- ✓ JSON files deserialize correctly.
- ✓ Providers still implement `IFlightStatusProvider`.
- ✓ Stub data is loaded exactly once.
- ✓ Lookups still use the cached collection.
- ✓ Behaviour remains deterministic.
- ✓ The solution builds successfully.

==========================================================
Output
==========================================================

Modify ONLY

- Providers/AeroTrack/AeroTrackProvider.cs
- Providers/QuickFlight/QuickFlightProvider.cs
- Providers/Data/AeroTrackData.json
- Providers/Data/QuickFlightData.json
- FlightStatus.Api.csproj (only if necessary)

When complete

1. Build the solution.

2. Resolve any compile errors.

3. Report which files were modified.

4. Stop.

Do not continue to implementing the FlightAggregatorService.
```

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 6

```text
The project skeleton has already been created.

The following phases have already been completed:

- ✓ Phase 1 – Domain layer
- ✓ Phase 2 – Provider models
- ✓ Phase 3 – Provider implementations using JSON stub data

There is a `spec.md` file in the repository root.

Treat `spec.md` as the **only** implementation specification.

Read `spec.md` completely before making any changes.

Do not redesign the architecture.

Do not modify previously completed code unless required for compilation.

=========================================================
Scope
=========================================================

Implement ONLY

FlightStatus.Api

Services/

    FlightAggregatorService.cs

Do not modify any other production source files.

Do not implement tests.

Do not implement endpoints.

Do not modify Program.cs.

=========================================================
Objective
=========================================================

Implement the application service responsible for querying every provider concurrently and returning a single unified FlightStatusResult.

This service contains ALL aggregation logic.

Providers remain simple data sources.

=========================================================
Responsibilities
=========================================================

The `FlightAggregatorService` is responsible for:

- ✓ Querying every provider concurrently
- ✓ Collecting all provider responses
- ✓ Ignoring providers that return `null`
- ✓ Selecting the correct result according to the merge rules
- ✓ Returning `null` when no provider contains the flight

Providers remain responsible only for:

- Lookup
- Mapping
- provider-specific status translation

=========================================================
Dependency Injection Design
=========================================================

The constructor should receive

IEnumerable<IFlightStatusProvider>

Store the providers in a private readonly field.

Do not inject

- IServiceProvider

- IConfiguration

- ILogger

- factories

- repositories

=========================================================
Execution
=========================================================

Query every provider concurrently.

Do NOT execute providers sequentially.

Use the standard .NET approach for concurrent asynchronous operations.

Do not create custom threading logic.

=========================================================
Merge Rules
=========================================================

After every provider finishes

remove all null results.

If no provider returns data

return null.

If exactly one provider returns data

return it directly.

If multiple providers return data

apply the following rules.

Rule 1

Choose the result with the most recent LastUpdatedUtc.

Rule 2

If multiple results have identical LastUpdatedUtc values

choose the result containing the greatest amount of information.

Information richness should prefer populated optional fields such as

- ActualDeparture

- ActualArrival

- Gate

- Terminal

- DelayReason

Rule 3

If a tie still exists

return the first result in provider enumeration order.

This ensures deterministic behaviour.

=========================================================
Business Rules
=========================================================

The aggregator must NOT

- modify timestamps

- modify scheduled times

- modify provider data

- merge properties from multiple providers

The returned object must always be one provider's mapped result.

Do NOT create hybrid objects.

=========================================================
Exception Handling
=========================================================

If one provider throws an exception

the remaining providers should still contribute.

Ignore failed providers.

Continue processing successful providers.

Only return null if every provider failed or returned null.

Do not allow a single provider failure to fail the entire request.

Do not introduce retry logic.

Do not introduce resilience libraries.

=========================================================
Implementation Style
=========================================================

Keep the implementation inside FlightAggregatorService.

Private helper methods are acceptable when they improve readability.

Do not create

- MergeHelper

- AggregationHelper

- Comparator classes

- Strategy pattern

- Factory pattern

- Extension methods

The merge algorithm should remain easy to read.

=========================================================
Coding Standards
=========================================================

Use

- async/await

- nullable reference types

- LINQ only where it improves readability

Avoid unnecessarily clever implementations.

Optimise for readability.

=========================================================
Verification
=========================================================

Verify

Before finishing, verify:

- ✓ Providers execute concurrently.
- ✓ `null` provider responses are ignored.
- ✓ Provider exceptions are isolated.
- ✓ Merge rules exactly match `spec.md`.
- ✓ Behaviour remains deterministic.
- ✓ No hybrid objects are created.
- ✓ The solution builds successfully.

=========================================================
Output
=========================================================

Modify ONLY

- Services/FlightAggregatorService.cs

When complete

1. Build the solution.

2. Resolve compile errors.

3. Report modified files.

4. Stop.

Do not continue to Program.cs, dependency injection or API endpoints.
```

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 7

```text
The project skeleton has already been created.

The following phases have already been completed:

- ✓ Phase 1 – Domain layer
- ✓ Phase 2 – Provider models
- ✓ Phase 3 – Provider implementations
- ✓ Phase 4 – `FlightAggregatorService`

There is a `spec.md` file in the repository root.

Treat `spec.md` as the **only** implementation specification.

Read `spec.md` completely before making any changes.

Do not redesign the architecture.

Do not modify previously completed code unless required for compilation.

=========================================================
Scope
=========================================================

Implement ONLY

FlightStatus.Api

Endpoints/

    FlightStatusEndpoint.cs

Do not modify any other source files.

Do not modify Program.cs.

Do not implement tests.

=========================================================
Objective
=========================================================

Implement the Minimal API endpoint responsible for accepting requests, validating input, invoking FlightAggregatorService and returning the correct HTTP response.

This endpoint should contain ONLY API responsibilities.

=========================================================
Route
=========================================================

Implement the route exactly as defined in spec.md.

Do not introduce additional endpoints.

Do not version the API.

Do not create route groups unless already defined in the project.

=========================================================
Input
=========================================================

Accept

- flight number
- flight date

using the mechanism defined in spec.md.

=========================================================
Validation
=========================================================

The endpoint owns all input validation.

Validate

- Flight number is provided.

- Flight number is not whitespace.

- Flight date is provided.

Return

HTTP 400 Bad Request

for invalid requests.

Do not throw exceptions for validation failures.

Do not move validation into the service layer.

=========================================================
Service Invocation
=========================================================

Inject FlightAggregatorService into the endpoint.

Invoke exactly one service method.

Do not call providers directly.

=========================================================
Responses
=========================================================

If the service returns null

return

HTTP 404 Not Found.

If the service returns a FlightStatusResult

return

HTTP 200 OK

with the result serialized as JSON.

Do not wrap the response.

Do not create response DTOs.

Return the domain model exactly as defined.

=========================================================
Exception Handling
=========================================================

Do not implement global exception handling here.

Do not catch exceptions unless explicitly required by spec.md.

=========================================================
Implementation Style
=========================================================

Keep the endpoint thin.

No business logic.

No aggregation logic.

No mapping logic.

No provider logic.

The endpoint should only

- validate
- call the service
- return HTTP responses

=========================================================
Do NOT
=========================================================

Do not

- modify Program.cs
- register services
- create DTOs
- create validators
- introduce FluentValidation
- introduce MediatR
- introduce filters
- introduce middleware
- create helper classes

=========================================================
Verification
=========================================================

Verify

Before finishing, verify:

- ✓ The endpoint compiles.
- ✓ Request validation behaves correctly.
- ✓ HTTP 200 returns a `FlightStatusResult`.
- ✓ HTTP 400 is returned for invalid requests.
- ✓ HTTP 404 is returned when no matching flight exists.
- ✓ No business logic exists inside the endpoint.

=========================================================
Output
=========================================================

Modify ONLY

- Endpoints/FlightStatusEndpoint.cs

When complete

1. Build the solution.

2. Resolve compile errors.

3. Report modified files.

4. Stop.

Do not continue to Program.cs or dependency injection.
```

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 8

```text
The project implementation is nearly complete.

The following phases have already been completed:

- ✓ Phase 1 – Domain layer
- ✓ Phase 2 – Provider models
- ✓ Phase 3 – Provider implementations
- ✓ Phase 4 – `FlightAggregatorService`
- ✓ Phase 5 – Minimal API endpoint

There is a `spec.md` file in the repository root.

Treat `spec.md` as the **only** implementation specification.

Read `spec.md` completely before making any changes.

Do not redesign the architecture.

Do not modify previously completed files unless required for compilation.

=========================================================
Scope
=========================================================

Implement ONLY

FlightStatus.Api

Program.cs

Do not modify any other source files.

Do not implement tests.

=========================================================
Objective
=========================================================

Complete the application composition root.

Program.cs should only configure the application.

It must not contain business logic.

=========================================================
Dependency Injection
=========================================================

Register

- AeroTrackProvider

- QuickFlightProvider

as implementations of

IFlightStatusProvider.

Register

FlightAggregatorService

using the lifetime specified in spec.md.

Do not register unnecessary services.

=========================================================
Endpoint Registration
=========================================================

Register the Minimal API endpoint implemented in the previous phase.

Use the endpoint registration approach defined by the existing project structure.

Do not duplicate route definitions.

=========================================================
Middleware
=========================================================

Configure only the middleware required by spec.md.

Do not introduce additional middleware.

=========================================================
Do NOT
=========================================================

Do not add

- Swagger
- OpenAPI
- CORS
- Authentication
- Authorization
- Health checks
- Response compression
- Rate limiting
- API Versioning
- Serilog
- Logging configuration
- Global exception middleware
- Configuration binding
- Options pattern
- Hosted services
- Background services

Do not introduce any features not explicitly required by spec.md.

=========================================================
Implementation Style
=========================================================

Keep Program.cs minimal.

The file should only

- create the application builder
- register dependencies
- build the application
- register endpoints
- run the application

Nothing else.

=========================================================
Verification
=========================================================

Verify

Before finishing, verify:

- ✓ Both providers are registered with the dependency injection container.
- ✓ `FlightAggregatorService` is registered with the dependency injection container.
- ✓ The endpoint is mapped correctly.
- ✓ The application builds successfully.
- ✓ The application starts successfully.

=========================================================
Output
=========================================================

Modify ONLY

- Program.cs

When complete

1. Build the solution.

2. Resolve any compile errors.

3. Report the modified files.

4. Stop.

Do not continue to implementing tests.
```

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 9

```text
The production implementation is complete.

The following phases have already been completed:

- ✓ Phase 1 – Domain layer
- ✓ Phase 2 – Provider models
- ✓ Phase 3 – Provider implementations
- ✓ Phase 4 – `FlightAggregatorService`
- ✓ Phase 5 – Minimal API endpoint
- ✓ Phase 6 – Application composition

There is a `spec.md` file in the repository root.

Treat `spec.md` as the **only** implementation specification.

Read `spec.md` completely before making any changes.

Do **not** modify any production code.

=========================================================
Scope
=========================================================

Implement ONLY builder classes inside

FlightStatus.Tests

Builders/

    FlightStatusResultBuilder.cs

    AeroTrackModelBuilder.cs

    QuickFlightModelBuilder.cs

Do not implement any tests.

Do not modify production projects.

=========================================================
Objective
=========================================================

Create fluent builders that simplify test object creation.

These builders exist only for tests.

They should make every future test easy to read and maintain.

=========================================================
FlightStatusResultBuilder
=========================================================

Implement a fluent builder for FlightStatusResult.

Provide sensible defaults.

Expose fluent methods for every property.

Examples

WithFlightNumber(...)

WithFlightDate(...)

WithStatus(...)

WithScheduledDeparture(...)

WithScheduledArrival(...)

WithActualDeparture(...)

WithActualArrival(...)

WithTerminal(...)

WithGate(...)

WithDelayReason(...)

WithLastUpdatedUtc(...)

Build()

Each fluent method should return the builder.

=========================================================
AeroTrackModelBuilder
=========================================================

Create a builder for the AeroTrack raw model.

Populate every property with sensible defaults.

Expose fluent methods for every property.

Return the completed model from Build().

=========================================================
QuickFlightModelBuilder
=========================================================

Create a builder for the QuickFlight raw model.

Populate every property with sensible defaults.

Expose fluent methods for every property.

Return the completed model from Build().

=========================================================
Builder Design
=========================================================

Builders should:

- ✓ Use fluent method chaining.
- ✓ Contain sensible default values.
- ✓ Avoid `NullReferenceException`s.
- ✓ Allow overriding every property.
- ✓ Produce immutable production models.

Each `Build()` call must return a new object.

Do not reuse instances.

=========================================================
Coding Style
=========================================================

Builders should remain extremely small.

Do not introduce

- inheritance

- generic builders

- abstract builders

- base builders

- object mother pattern

- helper classes

Each builder should be completely independent.

=========================================================
Do NOT
=========================================================

Do not

- write unit tests

- write integration tests

- modify production code

- modify providers

- modify services

- modify endpoints

- modify Program.cs

=========================================================
Verification
=========================================================

Verify

Before finishing, verify:

- ✓ Builders compile successfully.
- ✓ Fluent method chaining works correctly.
- ✓ Each `Build()` call creates a valid object.
- ✓ Production code remains unchanged.

=========================================================
Output
=========================================================

Modify ONLY

- Builders/FlightStatusResultBuilder.cs

- Builders/AeroTrackModelBuilder.cs

- Builders/QuickFlightModelBuilder.cs

When complete

1. Build the solution.

2. Resolve compile errors.

3. Report modified files.

4. Stop.

Do not continue to writing tests.
```

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 10

````text
The application implementation is complete.

The test builders have already been implemented.

The following phases have already been completed:

- ✓ Phase 1 – Domain layer
- ✓ Phase 2 – Provider models
- ✓ Phase 3 – Provider implementations
- ✓ Phase 4 – `FlightAggregatorService`
- ✓ Phase 5 – Minimal API endpoint
- ✓ Phase 6 – Application composition
- ✓ Phase 7 – Test Builders

There is a `spec.md` file in the repository root.

Treat `spec.md` as the **only** implementation specification.

Read `spec.md` completely before making any changes.

Do not modify any production code.

Only implement or modify test code required for this phase.
Treat spec.md as the ONLY implementation specification.

Read spec.md completely before making any changes.

Do not modify any application code.

=========================================================
Pre-Implementation Review
=========================================================

Before writing any tests, review the implementation together with spec.md to determine the complete set of behaviours that require testing.

Perform a gap analysis by considering

- Positive scenarios
- Negative scenarios
- Boundary conditions
- Edge cases
- Error scenarios
- Null handling
- Missing data
- Optional field behaviour
- Case sensitivity
- Deterministic behaviour

Compare the identified scenarios against the planned test coverage.

If you identify additional test cases that are required to fully validate the implementation but are not explicitly listed in this prompt, include them in the implementation.

The objective is to achieve comprehensive behavioural coverage rather than implementing only the explicitly listed scenarios.

Only after completing this review should you begin implementing the tests.

=========================================================
Scope
=========================================================

Implement ONLY

FlightStatus.Tests

Providers/

    AeroTrackProviderTests.cs

    QuickFlightProviderTests.cs

Do not implement FlightAggregatorService tests.

Do not implement endpoint tests.

=========================================================
Objective
=========================================================

Write comprehensive unit tests for each provider.

Treat each provider as a black box implementing

IFlightStatusProvider.

Verify only observable behaviour.

Do not test private methods or implementation details.

=========================================================
Required Test Structure
=========================================================

Every test MUST follow the Arrange â†’ Act â†’ Assert pattern.

Separate the three sections with a blank line.

Use comments exactly as follows.

```csharp
// Arrange

// Act

// Assert
```

Each test should focus on one logical behaviour.

=========================================================
Test Naming
=========================================================

Use descriptive test names following the format

MethodName_Scenario_ExpectedResult

Examples

GetFlightStatusAsync_ExistingFlight_ReturnsFlightStatusResult

GetFlightStatusAsync_UnknownFlight_ReturnsNull

GetFlightStatusAsync_LowercaseFlightNumber_PerformsCaseInsensitiveLookup

## Minimum Test Coverage

For **both** providers, verify:

- ✓ An existing flight returns a `FlightStatusResult`.
- ✓ An unknown flight returns `null`.
- ✓ Flight lookup is case-insensitive.
- ✓ Lookup matches both flight number and date.
- ✓ Provider-specific status values are correctly mapped to `FlightStatus`.
- ✓ `ScheduledDeparture` is mapped correctly.
- ✓ `ScheduledArrival` is mapped correctly.
- ✓ `LastUpdatedUtc` is mapped correctly.

---

## AeroTrack-Specific Tests

Additionally, verify:

- ✓ `ActualDeparture` is mapped correctly.
- ✓ `ActualArrival` is mapped correctly.
- ✓ `Terminal` is mapped correctly.
- ✓ `Gate` is mapped correctly.
- ✓ `DelayReason` is mapped correctly.

---

## QuickFlight-Specific Tests

Verify:

- ✓ `ActualDeparture` is `null`.
- ✓ `ActualArrival` is `null`.
- ✓ `Terminal` is `null`.
- ✓ `Gate` is `null`.
- ✓ `DelayReason` is `null`.

These fields are intentionally unavailable from QuickFlight.

---

## JSON Behaviour

Verify:

- ✓ The provider successfully loads the JSON stub data.
- ✓ Lookups return the expected data.

Do **not** test JSON deserialization implementation details.

Only verify externally observable behaviour.

=========================================================
Test Style
=========================================================

Use

- xUnit

- FakeItEasy only if genuinely required

Instantiate the real provider.

Do not fake or mock the provider under test.

Use the existing builders wherever they improve readability.

Avoid duplicated setup.

Keep tests independent.

Tests must be deterministic.

=========================================================
Assertions
=========================================================

Prefer

- Assert.Equal

- Assert.Null

- Assert.NotNull

- Assert.True

- Assert.False

Group related assertions that validate the same behaviour.

Avoid unnecessary assertions.

=========================================================
Do NOT
=========================================================

Do not

- modify application code

- modify provider implementations

- test private methods

- duplicate production logic

- write integration tests

- write FlightAggregatorService tests

- write endpoint tests

=========================================================
Verification
=========================================================

Before completing the task, verify:

- ✓ All positive scenarios are covered.
- ✓ All negative scenarios are covered.
- ✓ All identified edge cases are covered.
- ✓ Boundary conditions have been tested where applicable.
- ✓ Every public behaviour has at least one corresponding test.
- ✓ No duplicate test cases exist.
- ✓ Every test follows the **Arrange → Act → Assert** pattern.
- ✓ Descriptive test names are used consistently.
- ✓ Application code remains unchanged.
- ✓ All tests pass.
- ✓ The solution builds successfully.

=========================================================
Output
=========================================================

Modify ONLY

- Providers/AeroTrackProviderTests.cs

- Providers/QuickFlightProviderTests.cs

When complete

1. Execute all tests.

2. Resolve any failing tests.

3. Ensure the solution builds successfully.

4. Report the modified files.

5. Stop.

Do not continue to FlightAggregatorService tests.
````

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 11

The application implementation is complete.

The test builders have already been implemented.

Provider unit tests have already been completed.

The following phases have already been completed:

- ✓ Phase 1 – Domain layer
- ✓ Phase 2 – Provider models
- ✓ Phase 3 – Provider implementations
- ✓ Phase 4 – FlightAggregatorService
- ✓ Phase 5 – Minimal API endpoint
- ✓ Phase 6 – Application composition
- ✓ Phase 7 – Test Builders
- ✓ Phase 8 – Provider Unit Tests

There is a `spec.md` file in the repository root.

Treat `spec.md` as the **only** implementation specification.

Read `spec.md` completely before making any changes.

Do not modify any application code.

# Only implement or modify test code required for this phase.

# Pre-Implementation Review

Before writing any tests, review FlightAggregatorService together with spec.md to determine the complete set of behaviours that require testing.

Perform a gap analysis by considering

- Positive scenarios
- Negative scenarios
- Boundary conditions
- Edge cases
- Exception handling
- Null handling
- Multiple provider responses
- Single provider responses
- Provider failures
- Timestamp precedence
- Information richness
- Tie-breaking rules
- Concurrent execution
- Deterministic behaviour

Compare the identified scenarios against the planned test coverage.

If additional behavioural scenarios are required for complete coverage, include them.

Only after completing this review should you begin implementing the tests.

=========================================================
Scope
=========================================================

Implement ONLY

FlightStatus.Tests

Services/

    FlightAggregatorServiceTests.cs

Do not implement endpoint tests.

=========================================================
Objective
=========================================================

Write comprehensive unit tests for FlightAggregatorService.

Treat providers as dependencies.

Fake the providers.

Test only the service's observable behaviour.

Do not test private methods.

=========================================================
Required Test Structure
=========================================================

Every test MUST follow the Arrange â†’ Act â†’ Assert pattern.

Separate each section with a blank line.

Use comments exactly as follows.

```csharp
// Arrange

// Act

// Assert
```

Each test should verify one logical behaviour.

=========================================================
Test Naming
=========================================================

Use descriptive test names following

MethodName_Scenario_ExpectedResult

Examples

GetFlightStatusAsync_NoProvidersReturnData_ReturnsNull

GetFlightStatusAsync_SingleProviderReturnsData_ReturnsProviderResult

GetFlightStatusAsync_MultipleProviders_ReturnsNewestResult

=========================================================
Dependencies
=========================================================

Use FakeItEasy to fake

IFlightStatusProvider

Do not instantiate the real providers.

The providers have already been tested independently.

Only the aggregation logic is under test.

=========================================================
Minimum Test Coverage
=========================================================

## Verify

- ✓ No providers return data → `null` is returned.
- ✓ One provider returns data → that result is returned.
- ✓ Multiple providers return data.
- ✓ The provider with the newest `LastUpdatedUtc` is selected.
- ✓ Older provider results are ignored.
- ✓ Equal `LastUpdatedUtc` values select the richer result.
- ✓ Equal `LastUpdatedUtc` values and equal richness select the first provider in enumeration order.
- ✓ `null` provider responses are ignored.
- ✓ A mixture of `null` and valid provider responses is handled correctly.
- ✓ All providers return `null` → `null` is returned.
- ✓ An empty provider collection is handled correctly.

=========================================================
Exception Handling
=========================================================

Verify

- ✓ One provider throws an exception while another succeeds.
- ✓ Multiple providers throw exceptions.
- ✓ All providers throw exceptions.
- ✓ Successful provider results are still considered when other providers fail.
- ✓ The `FlightAggregatorService` never fails solely because a single provider fails.

=========================================================
Concurrency
=========================================================

Verify behaviour consistent with concurrent execution.

Do not verify implementation details.

Do not test Task.WhenAll directly.

Test only observable behaviour.

=========================================================
Deterministic Behaviour
=========================================================

Verify repeated execution with identical provider responses always produces identical results.

=========================================================
Test Style
=========================================================

Use

- xUnit

- FakeItEasy

- Existing builders

Keep tests isolated.

Avoid duplicated setup.

Tests must remain deterministic.

=========================================================
Assertions
=========================================================

Prefer

- Assert.Equal

- Assert.Null

- Assert.NotNull

- Assert.Same

- Assert.True

- Assert.False

Avoid unnecessary assertions.

=========================================================
Do NOT
=========================================================

Do not

- modify application code

- instantiate real providers

- test private methods

- duplicate production logic

- write integration tests

- write endpoint tests

=========================================================
Verification
=========================================================

Before completing the task, verify:

- ✓ All positive scenarios are covered.
- ✓ All negative scenarios are covered.
- ✓ All identified edge cases are covered.
- ✓ Exception handling is fully covered.
- ✓ Merge rules are completely covered.
- ✓ Tie-breaking behaviour is fully covered.
- ✓ Deterministic behaviour is verified.
- ✓ Every public behaviour has at least one corresponding test.
- ✓ No duplicate test cases exist.
- ✓ Every test follows the **Arrange → Act → Assert** pattern.
- ✓ Descriptive test names are used consistently.
- ✓ Application code remains unchanged.
- ✓ All tests pass.
- ✓ The solution builds successfully.

=========================================================
Output
=========================================================

Modify ONLY

- Services/FlightAggregatorServiceTests.cs

When complete

1. Execute all tests.

2. Resolve any failing tests.

3. Ensure the solution builds successfully.

4. Report the modified files.

5. Stop.

Do not continue to endpoint tests.

`````

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

### Copilot Prompt 12

````text
The application implementation is complete.

The following phases have already been completed:

- ✓ Phase 1 – Domain layer
- ✓ Phase 2 – Provider models
- ✓ Phase 3 – Provider implementations
- ✓ Phase 4 – FlightAggregatorService
- ✓ Phase 5 – Minimal API endpoint
- ✓ Phase 6 – Application composition
- ✓ Phase 7 – Test Builders
- ✓ Phase 8 – Provider Unit Tests
- ✓ Phase 9 – FlightAggregatorService Unit Tests

There is a `spec.md` file in the repository root.

Treat `spec.md` as the **only** implementation specification.

Read `spec.md` completely before making any changes.

Do not modify any application code.

Do not modify existing unit tests unless required to fix compilation issues.

Only implement or modify test code required for this phase.

There is a #file:spec.md file in the repository root.

Treat spec.md as the ONLY implementation specification.

Read spec.md completely before making any changes.

Do not modify any application code unless a genuine defect is discovered while implementing the integration tests.

=========================================================
Pre-Implementation Review
=========================================================

Before writing any tests, review the complete HTTP request pipeline together with spec.md.

Identify every externally observable API behaviour that requires verification.

Perform a gap analysis covering

- Positive scenarios
- Negative scenarios
- Boundary conditions
- Invalid requests
- Missing resources
- HTTP status codes
- Response payloads
- JSON serialization
- Routing
- Dependency injection
- Request validation
- End-to-end request execution

If additional integration scenarios are required for complete coverage, include them.

Only after completing this review should you begin implementing the tests.

=========================================================
Scope
=========================================================

Implement ONLY

FlightStatus.Tests

Endpoints/

    FlightStatusEndpointIntegrationTests.cs

Do not modify unit tests.

=========================================================
Objective
=========================================================

Verify the application through real HTTP requests.

These are integration tests.

The complete request pipeline should execute as follows:

```text
HTTP Request
    │
    ▼
Routing
    │
    ▼
Endpoint
    │
    ▼
FlightAggregatorService
    │
    ▼
Providers
    │
    ▼
JSON Stub Data
    │
    ▼
HTTP Response
```

=========================================================
Application Hosting
=========================================================

Host the real application using the project's integration testing approach.

Use

WebApplicationFactory

(or the project's existing integration test host if already established).

Create an HttpClient from the test host.

Do not invoke endpoint methods directly.

=========================================================
Required Test Structure
=========================================================

Every test MUST follow the Arrange â†’ Act â†’ Assert pattern.

Separate each section with a blank line.

Use comments exactly as follows.

```csharp
// Arrange

// Act

// Assert
```

Each test should verify one logical behaviour.

=========================================================
Test Naming
=========================================================

Use

MethodName_Scenario_ExpectedResult

Examples

GetFlightStatus_ExistingFlight_Returns200Ok

GetFlightStatus_UnknownFlight_Returns404NotFound

GetFlightStatus_InvalidRequest_Returns400BadRequest

=========================================================
Minimum Test Coverage
=========================================================

Verify

✓ Existing flight returns HTTP 200

✓ Unknown flight returns HTTP 404

✓ Missing flight number returns HTTP 400

✓ Empty flight number returns HTTP 400

✓ Whitespace flight number returns HTTP 400

✓ Missing date returns HTTP 400 (if applicable)

✓ Response body matches FlightStatusResult

✓ JSON is correctly serialized

✓ Response Content-Type is application/json

✓ Routing resolves correctly

✓ Dependency injection resolves correctly

✓ The endpoint invokes the real FlightAggregatorService

=========================================================
Response Validation
=========================================================

Verify

✓ HTTP status code

✓ Response body

✓ FlightStatus

✓ FlightNumber

✓ FlightDate

✓ ScheduledDeparture

✓ ScheduledArrival

✓ LastUpdatedUtc

Verify provider-specific fields when applicable.

=========================================================
Integration Boundaries
=========================================================

Use the real

- Program.cs

- Dependency Injection

- Endpoint

- FlightAggregatorService

- Providers

- JSON stub data

Do not fake providers.

Do not mock services.

The objective is to validate the complete application.

=========================================================
Test Style
=========================================================

Use

- xUnit

- WebApplicationFactory

Avoid duplicated setup.

Tests must remain deterministic.

=========================================================
Do NOT
=========================================================

Do not

- modify application code unless a genuine defect is discovered

- bypass HTTP

- invoke endpoint methods directly

- mock providers

- mock FlightAggregatorService

- duplicate unit tests

=========================================================
Final Verification
=========================================================

After all tests have been implemented

Execute the complete solution.

Verify

✓ Every unit test passes

✓ Every integration test passes

✓ Solution builds successfully

✓ No compiler warnings introduced

✓ No failing tests

✓ All public behaviours described in spec.md are verified

✓ No duplicate tests exist

✓ Every test follows Arrange â†’ Act â†’ Assert

✓ The implementation remains consistent with spec.md

=========================================================
Output
=========================================================

Modify ONLY

- Endpoints/FlightStatusEndpointIntegrationTests.cs

If defects are discovered during testing, modify only the minimum application code required to fix the defect.

When complete

1. Execute the complete test suite.

2. Resolve any failing tests.

3. Ensure the solution builds successfully.

4. Report the modified files.

5. Summarise any defects discovered and the fixes applied.

6. Stop.
`````

Decision taken: this prompt advanced the backend implementation within the already approved architecture and specification scope.

## Frontend Build Prompts From This Chat

### Initial Frontend Project Structure

```text
You are implementing the Flight Status frontend.

Read frontend-spec.md and strictly follow its requirements.

Your task is ONLY to create the initial project structure and foundational files.
```

## Scope

Create only the following under flight-status-ui:

src/
├── api/
│ └── flightStatusApi.js
├── components/
│ ├── SearchForm/
│ ├── FlightCard/
│ ├── StatusBadge/
│ ├── ErrorMessage/
│ └── LoadingSpinner/
├── hooks/
│ └── useFlightStatus.js
├── utils/
│ └── formatters.js
├── styles/
│ └── globals.css
└── App.jsx

Create placeholder component files.

Each component should:

- export a functional React component
- render a minimal placeholder
- contain no business logic
- compile successfully

Create empty CSS Module files for each component.

Create globals.css with design tokens only.

Create placeholder API, hook and utility files.

Do NOT implement any functionality.

Do NOT style the application.

Do NOT create fetch logic.

Do NOT implement state management.

Do NOT implement validation.

Do NOT implement API integration.

Do NOT install additional libraries.

After implementation:

1. Verify the project builds successfully.
2. Summarise the created files.
3. Stop.

Do not proceed beyond this phase.

```

Decision taken: the frontend was scaffolded with only foundational files and placeholders.

### Application Layout

~~~text
Read frontend-spec.md.

Implement ONLY the application layout.

Scope:

- App.jsx
- globals.css

Implement:

- centered responsive page
- application title
- page container
- layout shell

Do NOT implement:

- SearchForm logic
- API calls
- loading state
- error state
- FlightCard
- StatusBadge

Use placeholders where necessary.

The layout should already resemble a polished airline application with:

- modern typography
- subtle shadows
- rounded cards
- generous spacing
- responsive layout

Do not modify files outside the allowed scope.

Build the application.

Stop after completion.
~~~

Decision taken: the frontend was scaffolded with only foundational files and placeholders.

### Application Layout

~~~text
Read frontend-spec.md.

Implement ONLY the application layout.

Scope:

- App.jsx
- globals.css

Implement:

- centered responsive page
- application title
- page container
- layout shell

Do NOT implement:

- SearchForm logic
- API calls
- loading state
- error state
- FlightCard
- StatusBadge

Use placeholders where necessary.

The layout should already resemble a polished airline application with:

- modern typography
- subtle shadows
- rounded cards
- generous spacing
- responsive layout

Do not modify files outside the allowed scope.

Build the application.

Stop after completion.
~~~

Decision taken: only the layout shell was implemented at this phase.

### SearchForm

~~~text
Read frontend-spec.md.

Implement ONLY SearchForm.

Allowed files:

- SearchForm.jsx
- SearchForm.module.css

Requirements:

Implement:

- Flight Number input
- Flight Date input
- Search button

Local state only.

Implement basic validation:

- required flight number
- required date

Display inline validation.

Expose:

onSearch(flightNumber, date)

Disable button when loading prop is true.

Do NOT call the API.

Do NOT import fetch.

Do NOT implement business logic.

Do NOT modify App.

Build successfully.

Stop after completion.
~~~

Decision taken: `SearchForm` owns local field state and validation, and only emits `onSearch`.

### StatusBadge

~~~text
Read frontend-spec.md.

Implement ONLY StatusBadge.

Allowed files:

- StatusBadge.jsx
- StatusBadge.module.css

Implement the status badge.

Supported statuses:

- OnTime
- Delayed
- Cancelled
- Diverted
- Unknown

Colour mapping:

Green
Amber
Red
Grey

Accept a status prop.

Return the styled badge.

No business logic.

No API logic.

Build successfully.

Stop.
~~~

Decision taken: `StatusBadge` owns status presentation and status-to-colour mapping.

### FlightCard

~~~text
Read frontend-spec.md.

Implement ONLY FlightCard.

Allowed files:

- FlightCard.jsx
- FlightCard.module.css

Render:

- Flight Number
- Provider
- Scheduled Departure
- Scheduled Arrival
- StatusBadge

Conditionally render:

- Gate
- Terminal
- Delay Reason

only when present.

Use formatting helpers from utils.

Do not implement formatting logic here.

No API logic.

No state management.

Build successfully.

Stop.
~~~

Decision taken: `FlightCard` remains presentational and uses formatter helpers instead of owning formatting logic.

### Formatters

~~~text
Read frontend-spec.md.

Implement ONLY formatters.js.

Implement reusable formatting helpers for:

- date
- time

Functions should be pure.

Do not modify components.

Build successfully.

Stop.
~~~

Decision taken: date and time formatting was isolated in pure utility functions.

### API Layer

~~~text
Read frontend-spec.md.

Implement ONLY:

api/flightStatusApi.js

Implement:

fetchFlightStatus(flightNumber, date)

Requirements:

- use fetch()
- read API base URL from Vite environment variable: baseUrl: localhost:7264 endpoint: GET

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
- construct query string
- validate HTTP response
- parse JSON
- normalise errors

Do not implement retries.

Do not modify components.

Do not modify App.

Build successfully.

Stop.
~~~

Decision taken: the API module owns fetch, URL construction, response validation, JSON parsing, and normalized errors.

### useFlightStatus Hook

~~~text
Read frontend-spec.md.

Implement ONLY:

hooks/useFlightStatus.js

Implement the async state machine.

State:

idle
loading
success
error

Expose:

status
data
error
search()

Use fetchFlightStatus().

Do not modify components.

Do not style anything.

Build successfully.

Stop.
~~~

Decision taken: the hook owns async state and exposes `status`, `data`, `error`, and `search()`.

### App Wiring

~~~text
Read frontend-spec.md.

Implement ONLY App.jsx.

Wire together:

- SearchForm
- useFlightStatus
- LoadingSpinner
- ErrorMessage
- FlightCard

Render according to state:

idle
loading
success
error

Do not modify component implementations.

Do not change API layer.

Build successfully.

Stop.
~~~

Decision taken: `App.jsx` acts as the composition root for the frontend.

### LoadingSpinner

~~~text
Implement ONLY LoadingSpinner.

Render:

- spinner
- Searching...

No business logic.

Stop.
~~~

Decision taken: `LoadingSpinner` remains presentational.

### ErrorMessage

~~~text
Implement ONLY ErrorMessage.

Display user-friendly errors.

Do not expose:

- stack traces
- HTTP status
- raw exceptions

Use modern styling.

Stop.
~~~

Decision taken: errors are shown in a friendly UI without exposing raw implementation details.

### Visual Presentation

~~~text
Read frontend-spec.md.

Improve ONLY the visual presentation.

Requirements:

- airline-inspired design
- polished card
- improved spacing
- improved typography
- responsive mobile layout
- consistent shadows
- smooth hover effects
- focus states

Do not change business logic.

Do not change API logic.

Do not refactor components.

Build successfully.

Stop.
~~~

Decision taken: only styling and visual presentation were improved at this phase.

```
