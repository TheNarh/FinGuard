namespace FinGuard.Domain.Risk;

public enum DetectionRuleType
{
    HighTransactionAmount,
    TransactionVelocity,
    UnusualSpending,
    NewBeneficiary,
    RepeatedFailedTransactions,
    RapidSuccessiveTransfers
}
