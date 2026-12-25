
# Claims Platform — Architecture and Design Review

## 1. Proposed Architecture

The solution follows a layered .NET architecture with an Angular frontend.

- **Angular UI:** Adjuster dashboard for searching claims, viewing details, reviewing history and updating claim status.
- **ASP.NET Core Web API:** Exposes claim listing, details and status update endpoints.
- **Application Layer:** Handles claim status change operations and lifecycle validation.
- **Domain Layer:** Contains claim entities, status enums and business rules.
- **Infrastructure Layer:** Handles Entity Framework Core, SQLite persistence, migrations and audit history.
- **Notification Service (planned):** Processes customer notifications independently of the claim update request.
- **Customer Tracker (planned):** Provides a read-only customer-facing claim status view.

## 2. Claim Status Update Flow

1. Adjuster selects a claim and requests a status change.
2. API validates the adjuster identity and request.
3. Application service checks the permitted status transition.
4. API checks the expected claim version to prevent stale updates.
5. Claim status and audit history are persisted transactionally.
6. Notification processing is triggered for transitions requiring customer communication.
7. UI refreshes the claim details and displays the latest status.

## 3. Reliability and Data Consistency

The claim update must not depend on the external notification provider being available.

The proposed notification design uses a transactional outbox:
- Save the claim update, audit record and notification event in one database transaction.
- A background worker reads pending notification events.
- Send notifications through a local vendor stub.
- Retry transient failures with bounded exponential backoff.
- Use a stable idempotency key to prevent duplicate messages.
- Track notification states such as Pending, Sent and Failed.
- Provide visibility into notification failures without rolling back a successful claim update.

## 4. Design Decisions and Rejected Alternatives

| Concern | Recommended approach | Avoid |
|---|---|---|
| Concurrent updates | Version check / optimistic concurrency | Last-write-wins |
| Status validation | Server-side lifecycle rules | UI-only validation |
| Status changes | Dedicated PATCH command | Whole-object PUT |
| Audit | Transactional history record | Untracked updates |
| Notifications | Outbox and background worker | Inline vendor call |
| Duplicate delivery | Idempotency key | Uncontrolled retries |
| Customer data | Minimum necessary data exposure | Storing unnecessary PII in browser storage |
| UI freshness | Refresh after updates and clear loading/error states | Frequent fixed-interval polling |

## 5. API Contract

- `GET /api/claims` — list claims with optional claim-number search.
- `GET /api/claims/{claimNumber}` — retrieve claim details and status history.
- `PATCH /api/claims/{claimNumber}/status` — request a status change using `newStatus`, `expectedVersion` and optional `rejectionReason`.
- `X-Adjuster-Id` — identifies the requesting adjuster in the current assessment implementation.

The API returns appropriate success, validation, not-found and concurrency responses.

## 6. Customer Experience

The customer-facing tracker should expose only the information needed to understand claim progress. It should provide plain-language status descriptions, last-updated information, accessible controls and clear network error states. Internal adjuster information and unnecessary customer data must not be exposed.

## 7. Current Status and Next Steps

Implemented and locally verified:
- Layered .NET solution.
- SQLite persistence and migrations.
- Claim lifecycle validation.
- Version checks and audit history.
- Adjuster dashboard and API integration.

Remaining:
- Transactional notification outbox and background processing.
- Vendor stub with retry and idempotency behaviour.
- Customer-facing tracker.
- Additional automated tests and operational documentation.

These remaining items are proposed design work, not claimed as completed functionality.
