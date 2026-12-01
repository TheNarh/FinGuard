# FinGuard — Risk Scoring Specification

**Status:** Initial MVP scoring policy

## 1. Purpose

This document defines how FinGuard evaluates suspicious transaction patterns and converts the results into a risk score and decision.

The initial implementation uses deterministic, configurable rules.

The same transaction context and the same rule versions must produce the same assessment result.

## 2. Risk Score

Every completed assessment produces a score between 0 and 100.

A higher score indicates greater transaction risk.

The score is calculated by adding the weights of all triggered rules:

Risk Score = MIN(100, Sum of Triggered Rule Weights)

Rules that are NOT_TRIGGERED contribute zero.

Rules that are NOT_EVALUATED do not contribute to the score. Their evaluation status and explanation must still be recorded.

## 3. Initial Decision Thresholds

| Risk Score | Decision | Meaning |
|---|---|---|
| 0–29 | APPROVE | No significant risk detected |
| 30–69 | REVIEW | Additional investigation required |
| 70–100 | DECLINE | High risk detected |

These thresholds are configurable.

The score and decision must be calculated using the same active decision-policy version for a given assessment.

## 4. Initial Detection Rules

The following weights are starting values for the MVP. They are not production-calibrated fraud probabilities.

| Rule | Initial Weight | What it detects |
|---|---:|---|
| High transaction amount | 20 | Transaction exceeds a configured amount threshold |
| Transaction velocity | 20 | Too many transactions within a rolling time window |
| Unusual spending | 20 | Transaction amount is unusually high compared with customer history |
| New beneficiary | 10 | Customer is sending money to a beneficiary not previously used |
| Repeated failed transactions | 15 | Several recent transactions have failed |
| Rapid successive transfers | 15 | Multiple transfers occur with unusually short intervals |

Maximum possible combined weight: 100.

Weights must be configurable, and the final score must never exceed 100.

## 5. Rule Behaviour

### 5.1 High Transaction Amount

Purpose:

Detect transactions that exceed a configured amount threshold.

Example:

A rule is configured to trigger above GHS 5,000.

A customer initiates a GHS 8,000 transfer.

Result:
- Outcome: TRIGGERED
- Weight: 20
- Explanation: Transaction amount exceeds the configured threshold.

The threshold must be configurable by currency. FinGuard must not compare amounts in different currencies as if they were equivalent.

### 5.2 Transaction Velocity

Purpose:

Detect unusually high transaction volume within a rolling time window.

Example:

A rule is configured for five or more transactions within ten minutes.

A customer initiates six transfers within that period.

Result:
- Outcome: TRIGGERED
- Weight: 20
- Explanation: Transaction count exceeded the configured limit within the rolling window.

This rule focuses on transaction count.

### 5.3 Unusual Spending

Purpose:

Detect a transaction that is significantly different from the customer's historical transaction behaviour.

Example:

A customer's average transaction amount over the previous 30 days is GHS 150.

The customer initiates a GHS 8,000 transfer.

The transaction is significantly above the customer's normal behaviour.

An initial development configuration may use:
- A minimum of five qualifying historical transactions.
- A transaction amount at least five times the historical average.

Result:
- Outcome: TRIGGERED when the configured conditions are met.
- Weight: 20
- Explanation: Transaction amount is significantly higher than the customer's historical average.

The historical period, minimum sample size, and deviation multiplier must be configurable.

### 5.4 New Beneficiary

Purpose:

Detect transfers to beneficiaries the customer has not previously used.

Example:

A customer has transferred money to three known beneficiaries for several months.

The customer suddenly initiates a large transfer to a new beneficiary.

Result:
- Outcome: TRIGGERED
- Weight: 10
- Explanation: Beneficiary has not previously appeared in the customer's transaction history.

A new beneficiary is a risk signal, not proof of fraud.

### 5.5 Repeated Failed Transactions

Purpose:

Detect repeated failed transaction attempts within a configured time window.

Example:

A customer makes four failed transfer attempts within ten minutes before attempting another transaction.

Result:
- Outcome: TRIGGERED
- Weight: 15
- Explanation: Failed transaction count exceeded the configured limit.

The rule must use clearly defined transaction statuses and must not count unrelated or duplicate events as separate failures.

### 5.6 Rapid Successive Transfers

Purpose:

Detect multiple transfers initiated with unusually short intervals between them.

Example:

A customer initiates three transfers within 60 seconds, with each transfer occurring less than 30 seconds after the previous one.

Result:
- Outcome: TRIGGERED
- Weight: 15
- Explanation: Transfers occurred with unusually short intervals.

This rule focuses on the time gaps between transfers, while transaction velocity focuses on the total count within a rolling window.

## 6. Example Assessment

Consider this transaction:

- Customer's normal transaction amount: GHS 150.
- New transaction amount: GHS 8,000.
- Beneficiary: New.
- Recent activity: Six transfers within ten minutes.
- Recent failed attempts: Four.

Assume the configured rules produce these results:

| Rule | Result | Weight |
|---|---|---:|
| High transaction amount | TRIGGERED | 20 |
| Transaction velocity | TRIGGERED | 20 |
| Unusual spending | TRIGGERED | 20 |
| New beneficiary | TRIGGERED | 10 |
| Repeated failed transactions | TRIGGERED | 15 |
| Rapid successive transfers | NOT_TRIGGERED | 0 |

Total risk score:

20 + 20 + 20 + 10 + 15 = 85

Final decision:

**DECLINE**

Explanation:

The transaction exceeded the configured amount threshold, differed significantly from the customer's normal spending, involved a new beneficiary, and followed unusually high recent transaction activity and repeated failures.

The result is explainable because the assessment retains each rule's outcome and the exact rule version used.

## 7. Missing or Insufficient Data

A rule must not invent evidence.

Examples:

- If historical transaction data is unavailable, unusual spending is NOT_EVALUATED.
- If beneficiary history is unavailable, the new-beneficiary rule is NOT_EVALUATED.
- If recent failed transaction data is unavailable, the failed-transaction rule is NOT_EVALUATED.

The assessment must record:
- Which rules were not evaluated.
- Why they could not be evaluated.
- Which rules did run successfully.

Missing information must not automatically be interpreted as a triggered rule or as proof that a transaction is safe.

If critical data is unavailable or the engine cannot complete a reliable assessment, it must return an explicit failure or indeterminate result rather than silently approving the transaction.

## 8. Rule Configuration and Versioning

Each rule configuration must have:
- A stable rule ID.
- A version number.
- An enabled state.
- A weight.
- Its parameters and thresholds.
- An effective timestamp.

When a rule changes:
1. Create a new version.
2. Preserve the previous version.
3. Use the appropriate active version for subsequent assessments.
4. Record the configuration change in the audit history.

A completed assessment must retain the exact rule versions and decision policy used.

## 9. Determinism and Consistency

For the same:
- Transaction input.
- Customer activity snapshot.
- Enabled rule versions.
- Decision-policy version.

FinGuard must produce the same:
- Rule evaluation outcomes.
- Risk score.
- Decision.
- Explanations.

The assessment must use a consistent snapshot of rule configuration. A rule update occurring during an assessment must not cause different parts of that assessment to use different versions.

## 10. Important Limitations

The initial weights and example thresholds are development defaults.

They are not statistically validated fraud probabilities and must not be represented as such.

Before production use, thresholds and weights require calibration against representative transaction data, fraud outcomes, false-positive rates, and operational review capacity.

The MVP demonstrates a reliable and explainable rules-based engine, not a complete production fraud programme.
