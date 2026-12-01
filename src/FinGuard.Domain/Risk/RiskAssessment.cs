namespace FinGuard.Domain.Risk;

public sealed class RiskAssessment
{
    public int RiskScore { get; }
    public RiskDecision Decision { get; }
    public DateTimeOffset AssessedAt { get; }
    public IReadOnlyList<RuleEvaluation> RuleEvaluations { get; }

    internal RiskAssessment(
        int riskScore,
        RiskDecision decision,
        DateTimeOffset assessedAt,
        IEnumerable<RuleEvaluation> ruleEvaluations)
    {
        RiskScore = riskScore;
        Decision = decision;
        AssessedAt = assessedAt;
        RuleEvaluations = Array.AsReadOnly(ruleEvaluations.ToArray());
    }
}
