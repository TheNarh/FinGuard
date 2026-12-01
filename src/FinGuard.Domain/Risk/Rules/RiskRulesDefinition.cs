namespace FinGuard.Domain.Risk.Rules;

public sealed record RiskRuleDefinition
{
    public DetectionRuleType RuleType { get; }
    public int Version { get; }
    public bool Enabled { get; }
    public int Weight { get; }

    public RiskRuleDefinition(
        DetectionRuleType ruleType,
        int version,
        bool enabled,
        int weight)
    {
        if (!Enum.IsDefined(ruleType))
            throw new ArgumentOutOfRangeException(nameof(ruleType));

        if (version < 1)
            throw new ArgumentOutOfRangeException(nameof(version));

        if (weight is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(weight));

        RuleType = ruleType;
        Version = version;
        Enabled = enabled;
        Weight = weight;
    }
}