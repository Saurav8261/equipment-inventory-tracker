# Equipment Inventory Tracker (C# + React)

A full-stack CRUD application I built while learning ASP.NET Core and React together. The backend follows a controller-service architecture with Dependency Injection — the standard pattern used in real .NET projects — and the frontend consumes the API via fetch calls.

## Project Structure
```
EquipmentTracker/
├── backend/
│   ├── Controllers/
│   │   └── EquipmentController.cs   # Handles HTTP requests/responses
│   ├── Services/
│   │   ├── IEquipmentService.cs     # Interface for DI
│   │   └── EquipmentService.cs      # Business logic + in-memory storage
│   ├── Models/
│   │   └── Equipment.cs             # Data model
│   ├── Program.cs                   # App startup and DI registration
│   └── backend.csproj
└── frontend/
    ├── src/
    │   ├── App.jsx                  # Main UI and API calls
    │   └── main.jsx                 # React entry point
    ├── index.html
    └── package.json
```

## Why this structure

I deliberately separated controllers and services rather than putting all logic in the controller. The `EquipmentController` only handles HTTP — routing, request parsing, response codes. The actual data logic lives in `EquipmentService`, which is injected via the `IEquipmentService` interface registered in `Program.cs`.

This makes the service swappable — for example, replacing the in-memory list with a real database (Entity Framework Core + SQL) would only require changing the service implementation, not touching the controller at all.

## Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Node.js (v18+) and npm

## Running the backend

```bash
cd EquipmentTracker/backend
dotnet restore
dotnet run
```

Check the console output for the port the backend starts on (usually `http://localhost:5000` or similar). Update `API_URL` in `frontend/src/App.jsx` to match, then visit `http://localhost:<port>/swagger` to explore and test all endpoints.

## Running the frontend

```bash
cd EquipmentTracker/frontend
npm install
npm run dev
```

Visit `http://localhost:5173`.

## API Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| GET | /api/equipment | Get all equipment |
| GET | /api/equipment/{id} | Get one item by ID |
| POST | /api/equipment | Add new equipment |
| PUT | /api/equipment/{id} | Update equipment name/status |
| DELETE | /api/equipment/{id} | Delete equipment |

## What I learned building this
- How Dependency Injection works in ASP.NET Core and why it matters for testability
- CORS configuration — had to explicitly allow the React dev server's origin to call the API, which is a real gotcha when frontend and backend run on different ports
- How `fetch` works in React for making async API calls and handling loading/error states
- The difference between `Singleton`, `Scoped`, and `Transient` service lifetimes in .NET (used `Singleton` here since the in-memory list needs to persist across requests)

## Possible next steps
- Add Entity Framework Core + SQLite for persistent storage
- Add JWT-based authentication
- Add input validation (reject empty names, invalid status values)
- Add unit tests for the service layer
