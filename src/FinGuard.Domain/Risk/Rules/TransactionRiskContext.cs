using FinGuard.Domain.Common;

namespace FinGuard.Domain.Risk.Rules;

public sealed record TransactionRiskContext
{
    public Money Amount { get; }
    public Money? AverageTransactionAmount { get; }
    public int PreviousTransactionsInWindow { get; }
    public int PreviousFailedTransactionsInWindow { get; }
    public bool IsNewBeneficiary { get; }
    public int? SecondsSincePreviousTransaction { get; }

    public TransactionRiskContext(
        Money amount,
        Money? averageTransactionAmount,
        int previousTransactionsInWindow,
        int previousFailedTransactionsInWindow,
        bool isNewBeneficiary,
        int? secondsSincePreviousTransaction)
    {
        if (amount.MinorUnits <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (previousTransactionsInWindow < 0)
            throw new ArgumentOutOfRangeException(
                nameof(previousTransactionsInWindow));

        if (previousFailedTransactionsInWindow < 0)
            throw new ArgumentOutOfRangeException(
                nameof(previousFailedTransactionsInWindow));

        if (secondsSincePreviousTransaction < 0)
            throw new ArgumentOutOfRangeException(
                nameof(secondsSincePreviousTransaction));

        Amount = amount;
        AverageTransactionAmount = averageTransactionAmount;
        PreviousTransactionsInWindow = previousTransactionsInWindow;
        PreviousFailedTransactionsInWindow =
            previousFailedTransactionsInWindow;
        IsNewBeneficiary = isNewBeneficiary;
        SecondsSincePreviousTransaction =
            secondsSincePreviousTransaction;
    }
}