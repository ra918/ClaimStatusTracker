# ClaimStatusTracker

**InsureTech Digital — Claims Status Tracker**

A claims management application built using ASP.NET Core Web API, C#, Entity Framework Core, SQLite and Angular. The platform enables adjusters to search claims, view claim details, update claim statuses, review audit history and process customer notification events.

## 1. Technology Stack

### Backend
- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- SQLite
- REST APIs
- Background Services

### Frontend
- Angular
- TypeScript
- HTML and CSS

### Architecture
- Layered architecture
- Domain-driven business rules
- Entity Framework Core persistence
- Optimistic concurrency
- Audit history
- Transactional notification outbox
- Background notification processing

## 2. Solution Structure

```text
ClaimStatusTracker/
│
├── ClaimStatusTracker.Api/
│   ├── Controllers/
│   │   ├── ClaimsController.cs
│   │   └── NotificationMessagesController.cs
│   ├── Services/
│   │   ├── LocalNotificationVendor.cs
│   │   └── NotificationOutboxWorker.cs
│   └── Program.cs
│
├── ClaimStatusTracker.Application/
│   └── Services/
│
├── ClaimStatusTracker.Domain/
│   ├── Entities/
│   │   ├── Claim.cs
│   │   ├── ClaimStatusHistory.cs
│   │   └── NotificationOutboxMessage.cs
│   └── Enums/
│
├── ClaimStatusTracker.Infrastructure/
│   └── Persistence/
│       └── Migrations/
│
├── ClaimStatusTracker.Tests/
│
├── frontend/
│   ├── src/
│   └── proxy.conf.json
│
├── docs/
│   ├── SCOPING.md
│   ├── ARCHITECTURE.md
│   └── AI_WORKING_JOURNAL.md
│
└── README.md
```

## 3. Backend Setup

Prerequisites:
- .NET 10 SDK
- Git

From the repository root, restore dependencies:

```bash
dotnet restore ClaimStatusTracker.slnx
```

Build the solution:

```bash
dotnet build ClaimStatusTracker.slnx
```

Run the API:

```bash
dotnet run --project ClaimStatusTracker.Api --urls http://0.0.0.0:5044
```

The API is available at:

```text
http://localhost:5044
```

OpenAPI specification:

```text
http://localhost:5044/openapi/v1.json
```

The application applies Entity Framework Core migrations and seeds sample claims during startup.

The SQLite connection is configured using the `DefaultConnection` setting in the API configuration.

## 4. Frontend Setup

Prerequisites:
- Node.js
- npm

Open another terminal:

```bash
cd frontend
```

Install dependencies:

```bash
npm install
```

Start Angular:

```bash
npm start -- --host 0.0.0.0 --proxy-config proxy.conf.json
```

Frontend URL:

```text
http://localhost:4200
```

The Angular development proxy forwards `/api` requests to the backend running on port 5044.

## 5. Sample Claims

The application seeds three sample claims:

| Claim Number | Customer | Initial Status |
|---|---|---|
| CLM-1001 | Priya N. | Lodged |
| CLM-1002 | Marcus T. | UnderAssessment |
| CLM-1003 | Elena R. | AwaitingDocuments |

These initial values apply when creating a fresh database.

## 6. Claim Status Lifecycle

Supported statuses:

1. Lodged
2. UnderAssessment
3. AwaitingDocuments
4. Approved
5. RepairInProgress
6. Settled
7. Rejected

Permitted transitions:

| Current Status | Allowed Next Statuses |
|---|---|
| Lodged | UnderAssessment, Rejected |
| UnderAssessment | AwaitingDocuments, Approved, Rejected |
| AwaitingDocuments | UnderAssessment |
| Approved | RepairInProgress, Settled |
| Repair