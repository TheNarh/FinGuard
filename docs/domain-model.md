# FinGuard — Domain Model

**Status:** Initial MVP domain design

## 1. Purpose

This document defines the core business concepts in FinGuard and how they relate.

The domain model describes the financial risk problem independently of ASP.NET Core, Entity Framework Core, PostgreSQL, or HTTP.

## 2. Core Domain Concepts

### 2.1 Customer

Represents the customer whose transaction is being assessed.

Important information:
- Customer ID.
- Relevant transaction history.
- Historical average transaction amount.
- Known beneficiary identifiers.
- Recent failed transaction information.

A customer profile supplies behavioural context to the risk engine.

Example:

A customer normally transfers GHS 150. Their recent transaction history helps FinGuard identify whether a new GHS 8,000 transfer is unusual.

### 2.2 Transaction

Represents the financial transaction being assessed.

Important information:
- Transaction ID.
- Customer ID.
- Amount in minor currency units.
- Currency code.
- Beneficiary ID.
- Transaction timestamp.
- Channel.
- Relevant transaction status and context.

Money must be represented using integer minor units, not floating-point values.

Example:

GHS 125.50 is represented as 12,550 pesewas.

The transaction is the subject of an assessment. FinGuard does not execute the transaction.

### 2.3 RiskAssessment

Represents the result of evaluating a transaction.

Important information:
- Assessment ID.
- Transaction ID.
- Customer ID.
- Risk score.
- Decision.
- Assessment timestamp.
- Rule versions used.
- Individual rule evaluation results.
- Idempotency reference where applicable.

An assessment is an immutable historical record once completed.

Example:

A GHS 8,000 transfer may produce a score of 75 and a DECLINE decision. The assessment preserves the evidence that produced that result.

### 2.4 DetectionRule

Represents a configurable fraud detection rule.

Important information:
- Rule ID.
- Rule name.
- Description.
- Rule type.
- Enabled state.
- Weight.
- Configurable threshold or parameters.
- Current version.

Initial rule types:

1. High transaction amount.
2. Transaction velocity.
3. Unusual spending.
4. New beneficiary.
5. Repeated failed transactions.
6. Rapid successive transfers.

A rule determines whether a particular suspicious condition exists. It does not independently make the final transaction decision.

### 2.5 RuleVersion

Represents a specific version of a detection rule.

Important information:
- Rule ID.
- Version number.
- Weight at that version.
- Configuration and thresholds.
- Enabled state.
- Effective timestamp.

Rule versions are immutable.

Example:

If the high-amount threshold changes from GHS 5,000 to GHS 3,000, a previous assessment must still be explainable using the GHS 5,000 configuration that existed when it was evaluated.

### 2.6 RuleEvaluation

Represents the result of evaluating one rule against one assessment.

Important information:
- Rule ID.
- Rule version.
- Evaluation outcome.
- Weight applied.
- Explanation.
- Relevant observed value where appropriate.

Possible outcomes:

- TRIGGERED
- NOT_TRIGGERED
- NOT_EVALUATED

A rule may be NOT_EVALUATED when the required information is unavailable.

Example:

If customer history is unavailable, the unusual-spending rule cannot reliably compare the transaction against historical behaviour. It must not assume the rule passed.

### 2.7 InvestigationCase

Represents a fraud investigation associated with an assessment.

Important information:
- Case ID.
- Assessment ID.
- Assigned analyst.
- Case status.
- Investigation outcome.
- Created timestamp.
- Updated timestamp.

Initial case statuses:

- OPEN
- IN_PROGRESS
- RESOLVED
- CLOSED

Example:

A transaction receives a REVIEW decision. FinGuard creates an investigation case so an analyst can examine the transaction and record a conclusion.

### 2.8 CaseNote

Represents an entry in an investigation case.

Important information:
- Note ID.
- Case ID.
- Author ID.
- Note content.
- Created timestamp.

Investigation notes should be retained as an audit-friendly history rather than silently overwritten.

### 2.9 AuditEvent

Represents an important administrative or investigative action.

Examples:
- A detection rule was created.
- A rule threshold was changed.
- A rule was enabled or disabled.
- An investigation case was assigned.
- A case status was changed.

Important information:
- Event ID.
- Actor ID.
- Action.
- Target entity and ID.
- Timestamp.
- Relevant before-and-after values where appropriate.

## 3. Domain Relationships

- A Customer can have many Transactions.
- A Transaction can have many RiskAssessments over time, subject to the assessment/idempotency policy.
- A RiskAssessment contains multiple RuleEvaluations.
- A RuleEvaluation references the exact RuleVersion used.
- A DetectionRule has multiple RuleVersions.
- A RiskAssessment can have an InvestigationCase.
- An InvestigationCase can have many CaseNotes.
- Administrative and investigative actions produce AuditEvents.

## 4. Important Domain Invariants

1. Transaction amounts must be positive.
2. Currency codes must be valid and explicit.
3. A completed assessment must have a score between 0 and 100.
4. A completed assessment must have a valid decision.
5. A completed assessment must retain its rule evaluation evidence.
6. A historical assessment must not change when a rule is edited.
7. A rule version must not be modified after it has been used in a completed assessment.
8. A rule evaluation must identify the version that was evaluated.
9. Investigation cases must reference an existing assessment.
10. Case notes must identify their author and creation time.

## 5. Design Boundaries

The Domain layer owns:
- Business entities and value objects.
- Domain rules and invariants.
- Risk decision concepts.
- Domain-level behaviour.

The Application layer owns:
- Use cases.
- Orchestration of risk assessments.
- Interfaces for persistence and external dependencies.
- Transaction boundaries and application workflows.

The Infrastructure layer owns:
- Entity Framework Core.
- PostgreSQL persistence.
- Repository implementations.
- External technical integrations.

The API layer owns:
- HTTP endpoints.
- Request and response contracts.
- Authentication and authorisation configuration.
- HTTP-level validation and error responses.

The Domain layer must not depend on ASP.NET Core, Entity Framework Core, or PostgreSQL.

## 6. Implementation Note

This is a logical domain model, not a final database schema.

We will translate it into database tables, keys, indexes, and constraints during the persistence milestone. We should not create a separate database table for every concept automatically; the implementation must preserve the business invariants without unnecessary complexity.
