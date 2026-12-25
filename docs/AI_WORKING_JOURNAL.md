
# AI Working Journal — Claims Platform

## 1. Purpose

This journal records how AI assistance was used during the development of the Claims Management Platform, including accepted suggestions, technical decisions, challenges and human verification.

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
Recommended an expected-version check to prevent stale updates from overwriting newer claim changes.

**Decision:** Accepted.

**Verification:** A stale version update was tested and returned a conflict response.

### 2.4 Audit History

**AI contribution:**
Recommended recording previous status, new status, adjuster identity, timestamp and rejection reason.

**Decision:** Accepted.

**Verification:** A successful status change was checked to confirm that its audit entry was persisted and returned by the details API.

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

**Reason:** This improves the adjuster experience while backend validation remains authoritative.

**Verification:** For an UnderAssessment claim, the UI displayed AwaitingDocuments, Approved and Rejected only.

### 2.7 Rejection Validation

**AI contribution:**
Recommended requiring a rejection reason before submitting a rejection.

**Decision:** Accepted.

**Verification:** Submitting without a reason displayed a validation message and did not change the claim status or version.

### 2.8 Notification Reliability

**AI contribution:**
Recommended a transactional outbox, background worker, retry with backoff and idempotency keys.

**Decision:** Accepted as the proposed design.

**Reason:** Notification vendor failures should not undo successful claim updates, and retry attempts should not create duplicate messages.

**Implementation status:** Pending implementation and verification.

## 3. Suggestions Challenged or Deferred

- A complete customer-facing tracker and reliable notification subsystem were not included in the first functional UI milestone.
- Additional UI styling was deferred in favour of completing business functionality and mandatory assessment requirements.
- A production vendor integration was not assumed; the assessment calls for a locally simulated provider.
- AI-generated code was not treated as automatically correct. Build results, API responses and UI behaviour were checked during development.

## 4. Human Verification Performed

The following checks were carried out during development:

- .NET solution build succeeded.
- Claims listing API returned three sample claims.
- Claim details API returned customer details and history.
- Status update changed CLM-1001 from Lodged to UnderAssessment.
- Claim version increased from 1 to 2.
- Audit history recorded the adjuster and status change.
- Angular successfully loaded claims through the API proxy.
- Adjuster dashboard displayed claims and claim details.
- Valid next-status options were displayed.
- Rejection without a reason was blocked by frontend validation.

## 5. Remaining Work

- Implement and test reliable notification processing.
- Implement the customer-facing tracker.
- Add automated tests for lifecycle, concurrency, audit and notification behaviour.
- Complete final documentation and execution verification.

## 6. Conclusion

AI was used as a development assistant for architecture discussion, code drafting, troubleshooting and documentation. Technical suggestions were reviewed and validated through builds, API calls and UI testing. Final implementation decisions and verification remained part of the development process.
