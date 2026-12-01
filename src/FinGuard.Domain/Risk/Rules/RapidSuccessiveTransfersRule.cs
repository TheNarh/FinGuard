namespace FinGuard.Domain.Risk.Rules;

public sealed class RapidSuccessiveTransfersRule : RiskRuleBase
{
    private readonly int _maximumGapSeconds;

    public RapidSuccessiveTransfersRule(
        RiskRuleDefinition definition,
        int maximumGapSeconds)
        : base(definition, DetectionRuleType.RapidSuccessiveTransfers)
    {
        if (maximumGapSeconds < 1)
            throw new ArgumentOutOfRangeException(nameof(maximumGapSeconds));

        _maximumGapSeconds = maximumGapSeconds;
    }

    protected override (
        RuleEvaluationStatus Status,
        string Explanation) EvaluateCore(
            TransactionRiskContext context)
    {
        if (context.SecondsSincePreviousTransaction is not { } gap)
        {
            return (
                RuleEvaluationStatus.NotEvaluated,
                "There is no previous transaction timestamp to compare.");
        }

        if (gap <= _maximumGapSeconds)
        {
            return (
                RuleEvaluationStatus.Triggered,
                $"Previous transaction occurred only {gap} seconds ago.");
        }

        return (
            RuleEvaluationStatus.NotTriggered,
            "Time between transactions is within the expected range.");
    }
}