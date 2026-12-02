using FinGuard.Domain.Risk.Rules;

namespace FinGuard.Domain.Risk;

public sealed class RiskAssessmentEngine
{
    private readonly IReadOnlyList<IRiskRule> _rules;
    private readonly RiskDecisionPolicy _decisionPolicy;

    public RiskAssessmentEngine(
        IEnumerable<IRiskRule> rules,
        RiskDecisionPolicy decisionPolicy)
    {
        ArgumentNullException.ThrowIfNull(rules);
        ArgumentNullException.ThrowIfNull(decisionPolicy);

        var configuredRules = rules.ToArray();

        if (configuredRules.Length == 0)
        {
            throw new ArgumentException(
                "At least one detection rule must be configured.",
                nameof(rules));
        }

        if (configuredRules.Any(rule => rule is null))
        {
            throw new ArgumentException(
                "Detection rules cannot contain null entries.",
                nameof(rules));
        }

        var duplicateRuleTypes = configuredRules
            .GroupBy(rule => rule.RuleType)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();

        if (duplicateRuleTypes.Length > 0)
        {
            throw new ArgumentException(
                $"Duplicate detection rules found: {string.Join(", ", duplicateRuleTypes)}.",
                nameof(rules));
        }

        // Stable ordering makes assessment output predictable.
        _rules = Array.AsReadOnly(
            configuredRules
                .OrderBy(rule => rule.RuleType)
                .ToArray());

        _decisionPolicy = decisionPolicy;
    }

    public RiskAssessment Assess(
        TransactionRiskContext context,
        DateTimeOffset assessedAt)
    {
        ArgumentNullException.ThrowIfNull(context);

        var evaluations = _rules
            .Select(rule => rule.Evaluate(context))
            .ToArray();

        if (!evaluations.Any(evaluation => evaluation.IsEnabled))
        {
            throw new InvalidOperationException(
                "Risk assessment cannot proceed because all detection rules are disabled.");
        }

        return _decisionPolicy.Evaluate(
            evaluations,
            assessedAt);
    }
}