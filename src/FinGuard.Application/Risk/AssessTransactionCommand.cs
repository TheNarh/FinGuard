namespace FinGuard.Application.Risk;

public sealed record AssessTransactionCommand(
    string TransactionId,
    string CustomerId,
    string BeneficiaryId,
    long AmountMinorUnits,
    string Currency,
    DateTimeOffset OccurredAt);