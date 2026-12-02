namespace FinGuard.Domain.Risk.Rules;

public abstract class RiskRuleBase : IRiskRule
{
    protected RiskRuleDefinition Definition { get; }

    public DetectionRuleType RuleType => Definition.RuleType;

    protected RiskRuleBase(
        RiskRuleDefinition definition,
        DetectionRuleType expectedType)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (definition.RuleType != expectedType)
        {
            throw new ArgumentException(
                $"Expected rule type {expectedType}.",
                nameof(definition));
        }

        Definition = definition;
    }

    public RuleEvaluation Evaluate(TransactionRiskContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        if (!Definition.Enabled)
        {
            return new RuleEvaluation(
                RuleType,
                Definition.Version,
                RuleEvaluationStatus.NotEvaluated,
                0,
                "Rule is disabled.",
                isEnabled: false);
        }

        var result = EvaluateCore(context);

        var weightApplied =
            result.Status == RuleEvaluationStatus.Triggered
                ? Definition.Weight
                : 0;

        return new RuleEvaluation(
            RuleType,
            Definition.Version,
            result.Status,
            weightApplied,
            result.Explanation,
            isEnabled: true);
    }

    protected abstract (
        RuleEvaluationStatus Status,
        string Explanation) EvaluateCore(
            TransactionRiskContext context);
}