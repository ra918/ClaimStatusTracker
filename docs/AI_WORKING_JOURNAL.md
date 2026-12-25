# AI Working Journal — Claims Platform

## 1. Purpose

This journal records how AI assistance was used during development of the Claims Management Platform, including accepted suggestions, technical decisions, challenges and human verification.

## 2. AI Assistance and Decisions

### 2.1 Project Architecture and Scoping

**AI contribution:**
Suggested a layered .NET architecture separating API, Application, Domain and Infrastructure responsibilities.

**Decision:** Accepted.

**Reason:** This separation improves maintainability and keeps business rules independent of API and database implementation details.

### 2.2 Claim Status Lifecycle

**AI contribution:**
Suggested implementing permitted claim status transitions and rejecting invalid transitions at the backend.

**Decision:** Accepted.

**Reason:** Business rules must be enforced by the server rather than relying only on frontend restrictions.

### 2.3 Optimistic Concurrency

**AI contribution:**
Recommended expected-version checks to prevent stale updates from overwriting newer claim changes.

**Decision:** Accepted.

**Reason:** The application needs to detect conflicting updates and protect claim data.

### 2.4 Audit History

**AI contribution:**
Recommended recording previous status, new status, adjuster identity, timestamp and rejection reason.

**Decision:** Accepted.

**Verification:** A successful status change was checked to confirm that its audit entry was persisted and returned by the claim details API.

### 2.5 Angular Integration

**AI contribution:**
Provided initial Angular component, API integration, dashboard template and styling guidance.

**Decision:** Accepted with modifications.

**Challenges encountered:**
- Angular HTTP client provider was initially missing.
- DatePipe had to be imported.
- The .NET enum expected a numeric value while the Angular dropdown initially submitted a string.
- The UI needed a change-detection update after loading API data.

**Resolution:** The issues were corrected and the application was retested. Claim listing, details and status updates worked through the UI.

### 2.6 Claim Lifecycle in the UI

**AI contribution:**
Recommended showing only valid next statuses in the dropdown.

**Decision:** Accepted.

**Verification:** For an UnderAssessment claim, the UI displayed AwaitingDocuments, Approved and Rejected only.

### 2.7 Rejection Validation

**AI contribution:**
Recommended requiring a rejection reason before submitting a rejection.

**Decision:** Accepted.

**Verification:** Submitting without a reason displayed a validation message and did not change the claim status or version.

### 2.8 Notification Reliability

**AI contribution:**
Recommended a transactional outbox, background worker, local vendor simulation, retry with exponential backoff and idempotency keys.

**Decision:** Accepted and implemented.

**Implementation:**
- Added NotificationOutboxMessage entity.
- Added EF Core migration and SQLite table.
- Created notification events within the claim update transaction.
- Implemented a background notification worker.
- Implemented a local notification vendor simulation.
- Added retry handling and delivery status tracking.
- Added idempotency-key handling in the local vendor.

**Verification:**
- An eligible claim status transition created a Pending notification.
- The background worker processed the notification.
- A simulated vendor failure triggered a retry.
- The retry subsequently succeeded.
- SQLite confirmed the notification status as Sent, with AttemptCount 2 and a vendor message ID.

**Limitations:** The vendor is simulated and does not send real emails. Its idempotency cache is in memory and has not been verified across application restarts or multiple instances.

## 3. Suggestions Challenged or Deferred

- A separate customer-facing tracker was deferred to prioritise the adjuster workflow and notification reliability.
- Additional UI styling was deferred in favour of completing business functionality.
- Production vendor integration was not assumed; a local simulated provider was implemented.
- AI-generated code was not treated as automatically correct. Build results, API responses, database records and UI behaviour were checked during development.

## 4. Human Verification Performed

The following checks were performed:

- .NET solution build succeeded.
- Claims listing API returned three sample claims.
- Claim details API returned customer information and history.
- Claim status update changed CLM-1001 from Lodged to UnderAssessment.
- Claim version increased after the update.
- Audit history recorded the adjuster and status change.
- Angular successfully loaded claims through the API proxy.
- Adjuster dashboard displayed claims and claim details.
- Valid next-status options were displayed.
- Rejection without a reason was blocked.
- Notification outbox migration was applied.
- Claim update and notification event were persisted.
- Background notification processing was observed.
- Simulated notification failure triggered a retry.
- Retry successfully delivered the notification.
- SQLite confirmed Sent status, two attempts and a vendor message ID.
- Automated test execution completed with 11 passed, 0 failed and 0 skipped.

## 5. Remaining Work and Limitations

- Implement a separate customer-facing claim status tracker.
- Integrate a real email/SMS provider if required.
- Add durable idempotency storage.
- Expand automated tests for notification retries, duplicate requests, rate limiting and concurrency.
- Complete production authentication, authorization and monitoring if required.

## 6. Conclusion

AI was used as a development assistant for architecture discussion, code drafting, troubleshooting and documentation.

Technical suggestions were reviewed and validated through builds, API calls, UI testing and database inspection. Final implementation decisions and verification remained part of the development process.