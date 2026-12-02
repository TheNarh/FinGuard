using FinGuard.Domain.Risk;

namespace FinGuard.Application.Risk;

public sealed record AssessTransactionResult(
    string TransactionId,
    string CustomerId,
    int RiskScore,
    RiskDecision Decision,
    DateTimeOffset AssessedAt,
    IReadOnlyList<RuleEvaluation> RuleEvaluations);