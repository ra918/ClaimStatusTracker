
# Claims Platform — Scoping Note

## 1. Objective
Build a claims status tracking platform that allows adjusters to view claims, update claim statuses through validated transitions, and maintain an auditable status history. The platform should also support reliable customer notifications and customer-facing claim tracking.

## 2. In Scope
- Claims listing and claim-number search.
- Claim details and status history.
- Server-side claim lifecycle validation.
- Status updates using optimistic concurrency through a version number.
- Mandatory rejection reason.
- Audit history recording.
- Angular adjuster dashboard.
- Reliable customer notification integration.
- Customer-facing claim status tracking.
- API and architecture documentation.

## 3. Out of Scope
- Real insurance policy administration.
- Actual payment processing.
- Production email/SMS vendor integration.
- Production authentication and enterprise identity integration.
- Production infrastructure deployment.

## 4. Assumptions
- Sample claim data is sufficient for local demonstration.
- Adjuster identity is represented by a request header.
- SQLite is used for local persistence.
- Assessment-provided claim lifecycle transitions are authoritative.
- Notification failures must not prevent successful claim status updates.
- A local vendor stub will simulate notification delivery.

## 5. Key Risks
- Concurrent updates may overwrite newer claim changes without version checks.
- Invalid transitions may corrupt claim lifecycle data.
- Vendor outages may cause missed customer notifications.
- Duplicate retry attempts may send duplicate messages.
- Customer information must be protected from unnecessary exposure.

## 6. Delivery Priorities
1. Claim status updates, lifecycle validation, concurrency and audit.
2. Adjuster dashboard and API verification.
3. Reliable notifications with retry and idempotency.
4. Customer-facing claim tracking.
5. Automated testing and operational documentation.

## 7. Current Implementation Status
The claims API, SQLite persistence, lifecycle update flow, version checks, audit history and basic Angular adjuster dashboard have been implemented and locally verified.

Reliable notification processing and the customer-facing tracker remain outstanding at this stage and will be addressed in the remaining implementation work.
