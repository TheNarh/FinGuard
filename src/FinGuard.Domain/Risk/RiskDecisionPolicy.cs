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
                nameof(reviewThreshold));
        }

        if (declineThreshold is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(declineThreshold));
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
            .Where(e => e.Status == RuleEvaluationStatus.Triggered)
            .Sum(e => (long)e.WeightApplied);

        var riskScore = (int)Math.Min(totalWeight, 100);

        var hasIncompleteEvaluation = evaluations.Any(
            e => e.IsEnabled &&
                 e.Status == RuleEvaluationStatus.NotEvaluated);

        var decision = riskScore switch
        {
            var score when score >= DeclineThreshold =>
                RiskDecision.Decline,

            var score when hasIncompleteEvaluation ||
                           score >= ReviewThreshold =>
                RiskDecision.Review,

            _ => RiskDecision.Approve
        };

        return new RiskAssessment(
            riskScore,
            decision,
            assessedAt,
            evaluations);
    }
}