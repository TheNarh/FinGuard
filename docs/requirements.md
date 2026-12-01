# FinGuard — Product Requirements

**Status:** Initial MVP specification  
**Product:** FinGuard — Financial Fraud Detection Engine  
**Backend:** C# / ASP.NET Core (.NET 10)

## 1. Product Overview

FinGuard is a real-time financial transaction risk assessment engine. It evaluates transactions against configurable fraud detection rules, calculates a risk score, and returns an explainable recommendation.

Every completed assessment produces one of three decisions:

- **Approve:** No significant suspicious activity was detected.
- **Manual Review:** Suspicious signals require investigation.
- **Decline:** The transaction presents a high level of risk.

FinGuard is a decision-support engine. It does not initiate, settle, or transfer money.

## 2. Problem Statement

Financial institutions need to identify suspicious transactions before authorising them.

For example, a customer who normally transfers GHS 100–200 may suddenly initiate a GHS 8,000 transfer to a new beneficiary. A transaction like this deserves additional scrutiny.

FinGuard evaluates the transaction and relevant customer activity, identifies suspicious patterns, and explains its recommendation.

## 3. Product Objectives

1. Assess transactions consistently and quickly.
2. Detect suspicious transaction patterns using configurable rules.
3. Produce a risk score between 0 and 100.
4. Explain every triggered rule and resulting decision.
5. Preserve historical assessment and rule-version information.
6. Support fraud analysts investigating suspicious transactions.
7. Provide secure APIs for integration with financial applications.

## 4. Scope

### 4.1 MVP — In Scope

**Transaction risk assessment**
- Accept transaction and customer context.
- Evaluate enabled fraud detection rules.
- Calculate a risk score.
- Return an approve, manual review, or decline decision.
- Record the rules evaluated and their outcomes.
- Support idempotent assessment requests.

**Initial detection rules**
1. High transaction amount.
2. Transaction velocity.
3. Unusual spending compared with customer history.
4. New beneficiary.
5. Repeated failed transactions.
6. Rapid successive transfers.

**Rule management**
- Retrieve configured rules.
- Create and update rules.
- Enable and disable rules.
- Configure rule weights and thresholds.
- Preserve rule versions for historical explainability.
- Audit rule changes.

**Investigation**
- Create investigation cases from suspicious assessments.
- Assign cases to analysts.
- Add investigation notes.
- Update case status and outcome.
- Preserve case history.

**Assessment retrieval**
- Retrieve an assessment by ID.
- Retrieve assessments for a customer.
- Filter assessments by decision and date range.

### 4.2 Out of Scope for MVP

- Machine-learning fraud models.
- Automated payment execution or settlement.
- Direct bank-core integrations.
- Redis and distributed caching.
- RabbitMQ or other message brokers.
- Microservices and distributed deployment.
- Automated regulatory reporting.
- Advanced device fingerprinting.
- Complex graph-based fraud detection.

These may be considered when real requirements justify them.

## 5. Functional Requirements

| ID | Requirement |
|---|---|
| FR-001 | The system shall accept a transaction risk assessment request. |
| FR-002 | The system shall validate transaction and customer context. |
| FR-003 | The system shall evaluate all applicable enabled detection rules. |
| FR-004 | The system shall calculate a risk score between 0 and 100. |
| FR-005 | The system shall return APPROVE, REVIEW, or DECLINE. |
| FR-006 | The system shall explain every triggered rule. |
| FR-007 | The system shall persist completed risk assessments. |
| FR-008 | The system shall preserve the rule versions used by an assessment. |
| FR-009 | The system shall support idempotent assessment requests. |
| FR-010 | The system shall allow authorised administrators to manage detection rules. |
| FR-011 | The system shall audit changes to detection rules. |
| FR-012 | The system shall allow authorised analysts to create and manage investigation cases. |
| FR-013 | The system shall allow authorised users to retrieve assessment history. |
| FR-014 | The system shall enforce authentication and role-based authorisation. |

## 6. Initial API Surface

Base path: `/api/v1`

| Method | Endpoint | Purpose |
|---|---|---|
| POST | `/risk/assessments` | Assess a transaction |
| GET | `/risk/assessments/{id}` | Retrieve an assessment |
| GET | `/risk/customers/{id}/assessments` | Retrieve customer assessment history |
| GET | `/risk/cases` | List investigation cases |
| POST | `/risk/cases` | Create an investigation case |
| PATCH | `/risk/cases/{id}` | Update an investigation case |
| GET | `/risk/rules` | List detection rules |
| POST | `/risk/rules` | Create a detection rule |
| PATCH | `/risk/rules/{id}` | Update or enable/disable a rule |

## 7. Business Rules

1. Every completed assessment must have a risk score from 0 to 100.
2. A risk score of 0–29 produces APPROVE.
3. A risk score of 30–69 produces REVIEW.
4. A risk score of 70–100 produces DECLINE.
5. Decision thresholds must be configurable.
6. Only enabled rules participate in an assessment.
7. Rule weights and thresholds must be configurable.
8. Historical assessments must remain explainable after rule configuration changes.
9. Repeated requests with the same idempotency key and equivalent request must not create duplicate assessments.
10. Reusing an idempotency key with a different request must be rejected.
11. Missing historical information must not be treated as proof of suspicious activity. The affected rule must be marked as not evaluated.
12. A technical failure that prevents reliable assessment must never silently result in approval. The caller must receive an appropriate failure response and must not treat the transaction as approved.

## 8. Non-Functional Requirements

### Performance
- Initial target: assessment API p95 latency below 300 ms under a documented test workload.
- Performance targets must be verified through measurement, not assumed.

### Security
- Authenticated access to protected endpoints.
- Role-based access for administrators and analysts.
- Input validation.
- Secure handling of customer and transaction information.
- No sensitive payment credentials in logs.

### Reliability
- Deterministic assessment results for the same input and rule versions.
- Idempotent request handling.
- Explicit error handling.
- No approval when the assessment cannot be completed reliably.

### Auditability
- Preserve assessment decisions and rule evaluations.
- Record rule configuration changes.
- Record investigation activity.

### Maintainability
- Clear separation between domain, application, infrastructure, and API layers.
- Automated tests for business rules.
- Documented architecture decisions.

## 9. MVP Acceptance Criteria

The MVP is ready for its first demonstration when:

- A transaction can be assessed through the API.
- All six initial rules can be evaluated where their required data is available.
- Triggered rules contribute to a bounded risk score.
- The correct decision is returned for each configured threshold.
- The response explains why the decision was made.
- Assessments are persisted and retrievable.
- Duplicate requests are handled idempotently.
- Rule changes are versioned and audited.
- Automated tests cover scoring, decisions, and rule evaluation.
