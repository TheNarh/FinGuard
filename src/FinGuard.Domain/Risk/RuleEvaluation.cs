namespace FinGuard.Domain.Risk;

public sealed record RuleEvaluation
{
    public DetectionRuleType RuleType { get; }
    public int RuleVersion { get; }
    public RuleEvaluationStatus Status { get; }
    public int WeightApplied { get; }
    public string Explanation { get; }

    public RuleEvaluation(
        DetectionRuleType ruleType,
        int ruleVersion,
        RuleEvaluationStatus status,
        int weightApplied,
        string explanation)
    {
        if (ruleVersion < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ruleVersion),
                "Rule version must be at least 1.");
        }

        if (weightApplied is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(weightApplied),
                "Rule weight must be between 0 and 100.");
        }

        if (status == RuleEvaluationStatus.Triggered && weightApplied == 0)
        {
            throw new ArgumentException(
                "A triggered rule must have a positive weight.",
                nameof(weightApplied));
        }

        if (status != RuleEvaluationStatus.Triggered && weightApplied != 0)
        {
            throw new ArgumentException(
                "Only triggered rules can contribute to the risk score.",
                nameof(weightApplied));
        }

        if (string.IsNullOrWhiteSpace(explanation))
        {
            throw new ArgumentException(
                "An explanation is required.",
                nameof(explanation));
        }

        RuleType = ruleType;
        RuleVersion = ruleVersion;
        Status = status;
        WeightApplied = weightApplied;
        Explanation = explanation.Trim();
    }
}
