namespace FinGuard.Domain.Risk.Rules;

public interface IRiskRule
{
    DetectionRuleType RuleType { get; }

    RuleEvaluation Evaluate(TransactionRiskContext context);
}