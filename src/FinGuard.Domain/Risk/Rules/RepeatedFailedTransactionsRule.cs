namespace FinGuard.Domain.Risk.Rules;

public sealed class RepeatedFailedTransactionsRule : RiskRuleBase
{
    private readonly int _minimumPreviousFailures;

    public RepeatedFailedTransactionsRule(
        RiskRuleDefinition definition,
        int minimumPreviousFailures)
        : base(definition, DetectionRuleType.RepeatedFailedTransactions)
    {
        if (minimumPreviousFailures < 1)
            throw new ArgumentOutOfRangeException(
                nameof(minimumPreviousFailures));

        _minimumPreviousFailures = minimumPreviousFailures;
    }

    protected override (
        RuleEvaluationStatus Status,
        string Explanation) EvaluateCore(
            TransactionRiskContext context)
    {
        if (context.PreviousFailedTransactionsInWindow >=
            _minimumPreviousFailures)
        {
            return (
                RuleEvaluationStatus.Triggered,
                $"Customer has had {context.PreviousFailedTransactionsInWindow} failed transactions in the configured window.");
        }

        return (
            RuleEvaluationStatus.NotTriggered,
            "Customer's failed transaction count is within the configured limit.");
    }
}