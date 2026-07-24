# Flight Status

Flight Status is split into two apps in this workspace:

- `FlightStatus.Api` for the .NET backend
- `flight-status-ui` for the React + Vite frontend

## Prerequisites

- .NET 8 SDK
- Node.js 20+ and npm

## Run the backend

From the workspace root:

```powershell
dotnet restore FlightStatus.Api
dotnet build FlightStatus.Api
dotnet run --project FlightStatus.Api
```

The backend listens on:

- `https://localhost:7264`
- `http://localhost:5276`

## Run the UI

In a second terminal:

```powershell
cd flight-status-ui
npm install
npm run dev
```

The UI runs on the Vite dev server configured in `flight-status-ui/vite.config.js`.

The frontend proxies API requests to the backend during development, so no additional API URL setup is required for local development.

## Optional configuration

If you want to point the UI at a different backend, set one of these environment variables before starting Vite:

- `VITE_API_BASE_URL`
- `VITE_FLIGHT_STATUS_API_BASE_URL`

Use the full base URL, for example:

```powershell
$env:VITE_API_BASE_URL = 'https://localhost:7264'
```

## Recommended startup order

1. Restore backend dependencies with `dotnet restore FlightStatus.Api`.
2. Build the backend with `dotnet build FlightStatus.Api`.
3. Start the backend with `dotnet run --project FlightStatus.Api`.
4. In a second terminal, start the UI with `npm install` and `npm run dev` inside `flight-status-ui`.
5. Open the Vite URL shown in the terminal.

## Notes

- The UI expects the backend route `GET /flights/status`.
- If you change backend ports, update the Vite proxy in `flight-status-ui/vite.config.js` or set one of the environment variables above.
