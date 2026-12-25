# Claims Platform — Architecture and Design Review

## 1. Proposed Architecture

The solution follows a layered .NET architecture with an Angular frontend.

- **Angular UI:** Adjuster dashboard for searching claims, viewing details, reviewing history and updating claim status.
- **ASP.NET Core Web API:** Exposes claim listing, claim details and status update endpoints.
- **Application Layer:** Handles claim status change operations and lifecycle validation.
- **Domain Layer:** Contains claim entities, status enums and business rules.
- **Infrastructure Layer:** Handles Entity Framework Core, SQLite persistence, migrations and audit history.
- **Notification Outbox:** Persists notification events in the same transaction as claim updates and audit records.
- **Background Worker:** Processes pending notification events independently.
- **Local Vendor Stub:** Simulates notification delivery, latency, temporary failures and rate limiting.

## 2. Claim Status Update Flow

1. Adjuster selects a claim and requests a status change.
2. API validates the adjuster identity and request.
3. Application service checks the permitted status transition.
4. API checks the expected claim version to prevent stale updates.
5. Claim status and audit history are prepared.
6. An eligible notification event is created.
7. Claim, audit history and notification event are persisted in one database transaction.
8. Background worker retrieves pending notification events.
9. Local vendor simulates notification delivery.
10. Notification status is updated to Sent, Pending or Failed.

## 3. Reliability and Data Consistency

The claim update does not depend on the external notification provider being available.

The implemented notification design uses a transactional outbox:

- Claim status, audit history and notification event are saved atomically.
- A background worker reads pending notification events.
- Notifications are sent through a local vendor stub.
- Transient failures are retried with exponential backoff.
- A maximum of five attempts is configured.
- Idempotency keys help prevent duplicate notification acceptance.
- Notification delivery states include Pending, Sent and Failed.
- Missing customer email addresses are recorded as failed notifications with an explanatory error.

## 4. Local Notification Vendor

The local vendor simulates an external notification provider.

Implemented behaviour:

- Accepts notification requests through `POST /messages`.
- Returns HTTP 202 for accepted messages.
- Returns HTTP 429 when the rate limit is exceeded.
- Returns HTTP 503 for simulated temporary failures.
- Simulates delivery latency between 200 milliseconds and 3 seconds.
- Enforces a limit of five requests per second.
- Uses an in-memory idempotency cache with a 24-hour retention window.

The local vendor does not send real customer emails.

## 5. Design Decisions and Alternatives

| Concern | Implemented approach | Alternative avoided |
|---|---|---|
| Concurrent updates | Optimistic concurrency using version | Last-write-wins |
| Status validation | Server-side lifecycle rules | UI-only validation |
| Status changes | Dedicated PATCH command | Whole-object PUT |
| Audit | Persistent status history | Untracked updates |
| Notifications | Transactional outbox | Inline vendor call |
| Duplicate delivery | Idempotency key | Uncontrolled duplicate requests |
| Notification failures | Background retries | Blocking claim updates |
| Customer information | Minimum necessary data exposure | Unnecessary PII storage |

## 6. API Contract

- `GET /api/claims` — list claims with optional claim-number search.
- `GET /api/claims/{claimNumber}` — retrieve claim details and status history.
- `PATCH /api/claims/{claimNumber}/status` — request a status change using `newStatus`, `expectedVersion` and optional `rejectionReason`.
- `POST /messages` — accept notification requests through the local vendor stub.

The adjuster API currently uses the `X-Adjuster-Id` request header to identify the requesting adjuster.

## 7. Background Processing and Retry

The notification background worker:

- Checks the outbox periodically.
- Retrieves up to ten eligible pending messages per batch.
- Calls the local notification vendor.
- Updates notification delivery status.
- Retries transient failures using exponential backoff.
- Marks notifications as Failed when retries are exhausted or a permanent error occurs.

The retry delays are based on exponential backoff, with a maximum delay of 60 seconds.

## 8. Current Implementation Status

Implemented and locally verified:

- Layered .NET solution.
- SQLite persistence and EF Core migrations.
- Claim lifecycle validation.
- Version-based concurrency checks.
- Audit history.
- Adjuster dashboard and API integration.
- Transactional notification outbox.
- Local notification vendor simulation.
- Background notification worker.
- Retry and notification status tracking.

Notification testing confirmed that a simulated vendor failure triggered a retry, followed by successful delivery. SQLite recorded the notification as Sent with its vendor message ID and attempt count.

## 9. Known Limitations and Future Enhancements

- Separate customer-facing claim status tracker is not implemented.
- Real email/SMS vendor integration is not implemented.
- Idempotency storage is in memory and is not durable across vendor restarts or multiple instances.
- Additional automated tests are required for notification failure, duplicate requests, rate limiting and concurrency scenarios.
- Production authentication, authorization and monitoring require further implementation.

These limitations are explicitly identified rather than represented as completed functionality.

## 10. Conclusion

The implemented architecture provides a working claims management workflow with validated status transitions, optimistic concurrency, persistent audit history and reliable local notification processing.

The transactional outbox separates claim updates from notification delivery, allowing notification failures to be handled independently without rolling back successful claim operations.