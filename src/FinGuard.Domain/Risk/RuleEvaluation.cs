namespace FinGuard.Domain.Risk;

public sealed record RuleEvaluation
{
    public DetectionRuleType RuleType { get; }
    public int RuleVersion { get; }
    public RuleEvaluationStatus Status { get; }
    public int WeightApplied { get; }
    public string Explanation { get; }
    public bool IsEnabled { get; }

    public RuleEvaluation(
        DetectionRuleType ruleType,
        int ruleVersion,
        RuleEvaluationStatus status,
        int weightApplied,
        string explanation,
        bool isEnabled = true)
    {
        if (!Enum.IsDefined(ruleType))
            throw new ArgumentOutOfRangeException(nameof(ruleType));

        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));

        if (ruleVersion < 1)
            throw new ArgumentOutOfRangeException(nameof(ruleVersion));

        if (weightApplied is < 0 or > 100)
            throw new ArgumentOutOfRangeException(nameof(weightApplied));

        if (status == RuleEvaluationStatus.Triggered &&
            (!isEnabled || weightApplied == 0))
        {
            throw new ArgumentException(
                "A triggered rule must be enabled and have a positive weight.");
        }

        if (status != RuleEvaluationStatus.Triggered &&
            weightApplied != 0)
        {
            throw new ArgumentException(
                "Only triggered rules can contribute to the risk score.");
        }

        if (!isEnabled && status != RuleEvaluationStatus.NotEvaluated)
        {
            throw new ArgumentException(
                "A disabled rule must have NotEvaluated status.");
        }

        if (string.IsNullOrWhiteSpace(explanation))
            throw new ArgumentException(
                "An explanation is required.",
                nameof(explanation));

        RuleType = ruleType;
        RuleVersion = ruleVersion;
        Status = status;
        WeightApplied = weightApplied;
        Explanation = explanation.Trim();
        IsEnabled = isEnabled;
    }
}