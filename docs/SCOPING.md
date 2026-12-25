# Claims Platform — Scoping Note

## 1. Objective

Build a claims status tracking platform that allows adjusters to view claims, update claim statuses through validated transitions, maintain an auditable status history and process customer notification events reliably.

The solution uses a .NET Web API backend, SQLite persistence and an Angular adjuster dashboard.

## 2. In Scope

### Claims Management
- Claims listing and claim-number search.
- Claim details and status history.
- Claim status updates through REST APIs.
- Server-side claim lifecycle validation.
- Optimistic concurrency using claim version numbers.
- Mandatory rejection reason.
- Audit history recording for status changes.

### Adjuster Dashboard
- View available claims.
- Search claims by claim number.
- View claim information and status history.
- Display permitted next status transitions.
- Submit status updates and display validation messages.

### Notification Workflow
- Transactional notification outbox.
- Notification event persistence alongside claim and audit updates.
- Background notification processing.
- Local vendor simulation.
- Retry handling with exponential backoff.
- Idempotency-key handling.
- Notification delivery status tracking.

### Technical Deliverables
- Layered .NET architecture.
- SQLite database and EF Core migrations.
- Angular frontend.
- API and architecture documentation.
- Automated tests and local verification.

## 3. Out of Scope or Deferred

- Separate customer-facing claim status tracker.
- Production email/SMS provider integration.
- Production authentication and enterprise identity integration.
- Production infrastructure deployment.
- Distributed notification processing across multiple worker instances.
- Durable idempotency storage across vendor restarts.

## 4. Assumptions

- Sample claim data is sufficient for local demonstration.
- Adjuster identity is represented by a request header in the assessment implementation.
- SQLite is used for local persistence.
- The configured claim lifecycle transitions are authoritative.
- Notification failures must not roll back successful claim status updates.
- A local vendor stub simulates external notification delivery.
- Customer notification events are generated only for configured eligible status transitions.

## 5. Key Risks

- Concurrent updates may overwrite newer claim changes without version checks.
- Invalid transitions may corrupt the claim lifecycle.
- Notification vendor outages may delay customer communications.
- Duplicate notification attempts may cause repeated delivery without durable idempotency.
- In-memory vendor idempotency state is lost when the application restarts.
- Customer information must be protected from unnecessary exposure.
- A separate customer-facing tracker remains outstanding.

## 6. Design and Reliability Decisions

- Use layered architecture to separate business logic and infrastructure.
- Enforce claim lifecycle validation on the backend.
- Use optimistic concurrency for claim updates.
- Save claim updates, audit history and notification events in one database transaction.
- Process notifications independently through a background worker.
- Retry transient failures using exponential backoff.
- Track notification delivery states and failure reasons.
- Use idempotency keys to reduce duplicate notification acceptance.

## 7. Current Implementation Status

### Implemented and Locally Verified

- .NET Web API and layered solution structure.
- SQLite persistence and EF Core migrations.
- Claims listing and details APIs.
- Claim status update API.
- Claim lifecycle validation.
- Version-based concurrency checks.
- Audit history recording.
- Angular adjuster dashboard.
- Claim search and details display.
- Valid next-status filtering in the UI.
- Mandatory rejection reason validation.
- Transactional notification outbox.
- Local notification vendor simulation.
- Background notification worker.
- Exponential-backoff retry handling.
- Notification delivery status tracking.

### Verification Results

- Application build succeeded.
- All 11 automated tests passed in the observed test run.
- Claims API returned the sample claims.
- Claim status update and audit history were verified.
- Rejection without a reason was blocked.
- A simulated notification vendor failure triggered a retry.
- Notification delivery subsequently succeeded.
- SQLite recorded the notification as Sent with two attempts and a vendor message ID.

## 8. Remaining Work

- Implement a separate customer-facing claim status tracker.
- Add additional automated tests for notification retries, duplicate requests, rate limiting and concurrency.
- Integrate a real email/SMS provider if required.
- Introduce durable idempotency storage for production use.
- Implement production authentication, authorization and monitoring if required.

## 9. Delivery Summary

The core adjuster claims workflow and local notification reliability workflow have been implemented and verified.

The customer-facing tracker and additional production-level capabilities remain outstanding. These limitations are documented explicitly and are not represented as completed functionality.