namespace FinGuard.Domain.Risk.Rules;

public sealed class TransactionVelocityRule : RiskRuleBase
{
    private readonly int _maximumTransactions;

    public TransactionVelocityRule(
        RiskRuleDefinition definition,
        int maximumTransactions)
        : base(definition, DetectionRuleType.TransactionVelocity)
    {
        if (maximumTransactions < 1)
            throw new ArgumentOutOfRangeException(nameof(maximumTransactions));

        _maximumTransactions = maximumTransactions;
    }

    protected override (
        RuleEvaluationStatus Status,
        string Explanation) EvaluateCore(
            TransactionRiskContext context)
    {
        var totalTransactions =
            (long)context.PreviousTransactionsInWindow + 1;

        if (totalTransactions > _maximumTransactions)
        {
            return (
                RuleEvaluationStatus.Triggered,
                $"Customer has initiated {totalTransactions} transactions in the configured window, exceeding the limit of {_maximumTransactions}.");
        }

        return (
            RuleEvaluationStatus.NotTriggered,
            "Transaction frequency is within the configured limit.");
    }
}