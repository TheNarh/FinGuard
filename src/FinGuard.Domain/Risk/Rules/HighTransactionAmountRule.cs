using FinGuard.Domain.Common;

namespace FinGuard.Domain.Risk.Rules;

public sealed class HighTransactionAmountRule : RiskRuleBase
{
    private readonly Money _threshold;

    public HighTransactionAmountRule(
        RiskRuleDefinition definition,
        Money threshold)
        : base(definition, DetectionRuleType.HighTransactionAmount)
    {
        if (threshold.MinorUnits <= 0)
            throw new ArgumentOutOfRangeException(nameof(threshold));

        _threshold = threshold;
    }

    protected override (
        RuleEvaluationStatus Status,
        string Explanation) EvaluateCore(
            TransactionRiskContext context)
    {
        if (context.Amount.IsGreaterThan(_threshold))
        {
            return (
                RuleEvaluationStatus.Triggered,
                $"Transaction amount exceeds the configured threshold of {_threshold.MinorUnits} {_threshold.Currency} minor units.");
        }

        return (
            RuleEvaluationStatus.NotTriggered,
            "Transaction amount is within the configured threshold.");
    }
}