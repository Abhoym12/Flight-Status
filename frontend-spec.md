# Frontend Specification (frontend-spec.md)

## Purpose
This specification defines the implementation requirements for the Flight Status frontend. It is intended to guide AI coding agents and human developers toward a consistent, maintainable implementation.

## Technology Stack
- React (latest stable)
- Functional Components
- React Hooks
- JavaScript
- Vite
- CSS Modules
- Fetch API
- No Redux, Context, Zustand or other global state libraries

## Architecture
The application shall follow a simple layered architecture:
- UI Components
- Custom Hook
- API Service Layer
- Utility Functions

Business logic must not exist inside presentational components.

## Project Structure
```text
src/
├── api/
│   └── flightStatusApi.js
├── components/
│   ├── SearchForm/
│   ├── FlightCard/
│   ├── StatusBadge/
│   ├── ErrorMessage/
│   └── LoadingSpinner/
├── hooks/
│   └── useFlightStatus.js
├── utils/
│   └── formatters.js
├── styles/
│   └── globals.css
└── App.jsx
```

## Functional Requirements
The application MUST provide:
- Flight Number input
- Flight Date input
- Search button
- Loading indicator during API request
- Flight result card
- Friendly API error message

The result card MUST display:
- Flight Number
- Flight Status
- Scheduled Departure
- Scheduled Arrival

The following fields MUST only be rendered when present:
- Gate
- Terminal
- Delay Reason

## Status Colours
| Status | Colour |
|---|---|
| OnTime | Green |
| Delayed | Amber |
| Cancelled | Red |
| Diverted | Red |
| Unknown | Grey |

The colour mapping MUST be implemented in StatusBadge.

## State Management
State MUST be managed through useFlightStatus and expose:
- status (idle, loading, success, error)
- data
- error
- search()

## API Layer
Components MUST NOT call fetch() directly.
The API layer MUST:
- Build query strings
- Call the backend
- Validate HTTP responses
- Parse JSON
- Normalise errors

The backend base URL MUST come from an environment variable.

## Validation
Before an API call:
- Flight Number is required
- Date is required
- Date must be valid

## Error Handling
The application MUST distinguish between:
- Client validation errors
- Network failures
- Server failures
- Unexpected responses

Users MUST NOT see stack traces, raw exception messages or HTTP status codes.

## Loading
During a request:
- Disable Search button
- Show loading indicator
- Clear previous result
- Clear previous error

## Styling
The UI SHALL:
- Be centred and responsive
- Use card-based layout
- Use rounded corners
- Use subtle shadows
- Use generous spacing
- Use modern typography
- Use CSS Modules
- Use global design tokens

The design should feel clean and modern with an airline-inspired aesthetic.

## Accessibility
The implementation SHOULD:
- Use semantic HTML
- Associate labels with inputs
- Support keyboard navigation
- Display visible focus states
- Maintain sufficient colour contrast

## AI Agent Rules
An AI agent MUST:
- Follow the folder structure.
- Keep changes minimal.
- Avoid unnecessary abstractions.
- Avoid unrelated refactoring.
- Keep business logic outside UI components.
- Keep fetch logic inside the API layer.
- Build after implementation and fix any introduced compilation errors.
