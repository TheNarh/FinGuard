namespace FinGuard.Domain.Risk;

public sealed class RiskDecisionPolicy
{
    public int ReviewThreshold { get; }
    public int DeclineThreshold { get; }

    public RiskDecisionPolicy(
        int reviewThreshold = 30,
        int declineThreshold = 70)
    {
        if (reviewThreshold is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(reviewThreshold),
                "Review threshold must be between 1 and 100.");
        }

        if (declineThreshold is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(declineThreshold),
                "Decline threshold must be between 1 and 100.");
        }

        if (declineThreshold <= reviewThreshold)
        {
            throw new ArgumentException(
                "Decline threshold must be greater than review threshold.");
        }

        ReviewThreshold = reviewThreshold;
        DeclineThreshold = declineThreshold;
    }

    public RiskAssessment Evaluate(
        IEnumerable<RuleEvaluation> ruleEvaluations,
        DateTimeOffset assessedAt)
    {
        ArgumentNullException.ThrowIfNull(ruleEvaluations);

        var evaluations = ruleEvaluations.ToArray();

        long totalWeight = evaluations
            .Where(evaluation => evaluation.Status == RuleEvaluationStatus.Triggered)
            .Sum(evaluation => (long)evaluation.WeightApplied);

        var riskScore = (int)Math.Min(totalWeight, 100);

        var decision = riskScore switch
        {
            var score when score < ReviewThreshold => RiskDecision.Approve,
            var score when score < DeclineThreshold => RiskDecision.Review,
            _ => RiskDecision.Decline
        };

        return new RiskAssessment(
            riskScore,
            decision,
            assessedAt,
            evaluations);
    }
}
