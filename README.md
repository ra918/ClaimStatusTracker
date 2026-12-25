# ClaimStatusTracker

**InsureTech Digital — Claims Status Tracker**

A claims management application built using ASP.NET Core Web API, C#, Entity Framework Core, SQLite and Angular. The platform enables adjusters to search claims, view claim details, update claim statuses and review status change history.

## 1. Technology Stack

### Backend
- C#
- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- REST APIs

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

## 2. Solution Structure

```text
ClaimStatusTracker/
│
├── ClaimStatusTracker.Api/
│   ├── Controllers/
│   └── Program.cs
│
├── ClaimStatusTracker.Application/
│   └── Services/
│
├── ClaimStatusTracker.Domain/
│   ├── Entities/
│   └── Enums/
│
├── ClaimStatusTracker.Infrastructure/
│   └── Persistence/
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
- Angular CLI (available through the project dependencies)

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
| RepairInProgress | Settled |
| Settled | Terminal |
| Rejected | Terminal |

Rejection requires a reason.

The backend enforces lifecycle validation independently of frontend restrictions.

## 7. API Endpoints

### List Claims

```http
GET /api/claims
```

Optional claim-number search:

```http
GET /api/claims?search=CLM-1001
```

### Get Claim Details

```http
GET /api/claims/CLM-1001
```

Returns claim details and status change history.

### Update Claim Status

```http
PATCH /api/claims/CLM-1001/status
```

Required request header:

```http
X-Adjuster-Id: adjuster-001
```

Example request body:

```json
{
  "newStatus": 2,
  "expectedVersion": 1,
  "rejectionReason": null
}
```

Status values correspond to the backend enum:

| Status | Value |
|---|---:|
| Lodged | 1 |
| UnderAssessment | 2 |
| AwaitingDocuments | 3 |
| Approved | 4 |
| RepairInProgress | 5 |
| Settled | 6 |
| Rejected | 7 |

### API Response Handling

- `200 OK` — successful operation.
- `400 Bad Request` — invalid request or status transition.
- `404 Not Found` — claim not found.
- `409 Conflict` — version conflict or concurrent update.

## 8. Key Design Decisions

- Layered architecture separates API, application logic, domain models and infrastructure.
- Status changes use a dedicated PATCH endpoint.
- Backend lifecycle validation prevents invalid state transitions.
- Optimistic concurrency uses the claim version to detect stale updates.
- Status history records previous status, new status, adjuster identity, timestamp and rejection reason.
- Claim status updates and audit records are persisted together.
- The notification design proposes a transactional outbox and background processing to isolate vendor failures from claim updates.

## 9. Verification Performed

The following functionality has been manually verified during development:

- Solution build succeeded.
- API returned all three sample claims.
- Claim details endpoint returned customer details and status history.
- Successful claim status update.
- Claim version increment after status update.
- Audit history recording.
- Stale-version conflict handling.
- Angular dashboard loaded claims through the API proxy.
- Claim details and status history displayed in the UI.
- Only permitted next statuses displayed in the dropdown.
- Rejection without a reason blocked by frontend validation.

Automated test execution and coverage verification remain part of final validation.

## 10. Known Limitations and Next Steps

The following assessment requirements remain to be completed and verified:

- Local notification vendor stub.
- Transactional notification outbox and background worker.
- Notification retry, idempotency and delivery status tracking.
- Customer-facing claim status tracker.
- Additional automated tests covering lifecycle, concurrency, audit and notification reliability.
- Final end-to-end verification.

These are identified as outstanding work and are not represented as completed functionality.

## 11. Documentation

Additional project documentation:

- `docs/SCOPING.md` — scope, assumptions, exclusions and risks.
- `docs/ARCHITECTURE.md` — architecture and design review.
- `docs/AI_WORKING_JOURNAL.md` — AI assistance, decisions, challenges and verification.

## 12. Execution Notes

Run the backend and frontend in separate terminals.

Keep both development servers running while testing the application.

For assessment submission, review the outstanding requirements, run the automated tests and ensure that the documented implementation status matches the final code.