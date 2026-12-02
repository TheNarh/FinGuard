using FinGuard.Domain.Common;

namespace FinGuard.Application.Abstractions;

public sealed record CustomerRiskHistory(
    Money? AverageTransactionAmount,
    int PreviousTransactionsInWindow,
    int PreviousFailedTransactionsInWindow,
    bool IsNewBeneficiary,
    int? SecondsSincePreviousTransaction);