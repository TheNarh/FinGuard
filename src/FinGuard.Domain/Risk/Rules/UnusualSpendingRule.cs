namespace FinGuard.Domain.Risk.Rules;

public sealed class UnusualSpendingRule : RiskRuleBase
{
    private readonly decimal _averageMultiplier;

    public UnusualSpendingRule(
        RiskRuleDefinition definition,
        decimal averageMultiplier)
        : base(definition, DetectionRuleType.UnusualSpending)
    {
        if (averageMultiplier <= 1)
            throw new ArgumentOutOfRangeException(nameof(averageMultiplier));

        _averageMultiplier = averageMultiplier;
    }

    protected override (
        RuleEvaluationStatus Status,
        string Explanation) EvaluateCore(
            TransactionRiskContext context)
    {
        if (context.AverageTransactionAmount is not { } average ||
            average.MinorUnits <= 0)
        {
            return (
                RuleEvaluationStatus.NotEvaluated,
                "Customer's transaction history is insufficient to calculate an average.");
        }

        // Also verifies that both amounts use the same currency.
        _ = context.Amount.IsGreaterThan(average);

        var unusualThreshold =
            average.MinorUnits * _averageMultiplier;

        if (context.Amount.MinorUnits > unusualThreshold)
        {
            return (
                RuleEvaluationStatus.Triggered,
                $"Transaction amount is more than {_averageMultiplier} times the customer's average transaction amount.");
        }

        return (
            RuleEvaluationStatus.NotTriggered,
            "Transaction amount is consistent with the customer's average spending.");
    }
}