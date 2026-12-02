using FinGuard.Domain.Risk;

namespace FinGuard.Domain.Tests;

public sealed class RiskDecisionPolicyTests
{
    private readonly RiskDecisionPolicy _policy = new();

    private static readonly DateTimeOffset AssessmentTime =
        new(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(0, RiskDecision.Approve)]
    [InlineData(20, RiskDecision.Approve)]
    [InlineData(29, RiskDecision.Approve)]
    [InlineData(30, RiskDecision.Review)]
    [InlineData(50, RiskDecision.Review)]
    [InlineData(69, RiskDecision.Review)]
    [InlineData(70, RiskDecision.Decline)]
    [InlineData(85, RiskDecision.Decline)]
    [InlineData(100, RiskDecision.Decline)]
    public void Evaluate_ShouldReturnCorrectDecision(
        int weight,
        RiskDecision expectedDecision)
    {
        var evaluations = weight == 0
            ? Array.Empty<RuleEvaluation>()
            : new[] { TriggeredRule(weight) };

        var assessment = _policy.Evaluate(evaluations, AssessmentTime);

        Assert.Equal(weight, assessment.RiskScore);
        Assert.Equal(expectedDecision, assessment.Decision);
    }

    [Fact]
    public void Evaluate_ShouldAddWeightsFromTriggeredRules()
    {
        var evaluations = new[]
        {
            TriggeredRule(20),
            TriggeredRule(20),
            TriggeredRule(10)
        };

        var assessment = _policy.Evaluate(evaluations, AssessmentTime);

        Assert.Equal(50, assessment.RiskScore);
        Assert.Equal(RiskDecision.Review, assessment.Decision);
    }

    [Fact]
    public void Evaluate_ShouldNeverAllowScoreAbove100()
    {
        var evaluations = new[]
        {
            TriggeredRule(80),
            TriggeredRule(70)
        };

        var assessment = _policy.Evaluate(evaluations, AssessmentTime);

        Assert.Equal(100, assessment.RiskScore);
        Assert.Equal(RiskDecision.Decline, assessment.Decision);
    }

    [Fact]
    public void Evaluate_ShouldRequireReviewWhenEnabledRuleWasNotEvaluated()
    {
        var evaluations = new[]
        {
            TriggeredRule(20),
            new RuleEvaluation(
                DetectionRuleType.UnusualSpending,
                1,
                RuleEvaluationStatus.NotEvaluated,
                0,
                "Historical data is unavailable.")
        };

        var assessment = _policy.Evaluate(evaluations, AssessmentTime);

        Assert.Equal(20, assessment.RiskScore);
        Assert.Equal(RiskDecision.Review, assessment.Decision);
    }

    [Fact]
    public void Evaluate_ShouldNotRequireReviewForDisabledRule()
    {
        var evaluations = new[]
        {
            new RuleEvaluation(
                DetectionRuleType.NewBeneficiary,
                1,
                RuleEvaluationStatus.NotEvaluated,
                0,
                "Rule is disabled.",
                isEnabled: false)
        };

        var assessment = _policy.Evaluate(evaluations, AssessmentTime);

        Assert.Equal(0, assessment.RiskScore);
        Assert.Equal(RiskDecision.Approve, assessment.Decision);
    }

    [Fact]
    public void Evaluate_ShouldPreserveAssessmentTimestamp()
    {
        var assessment = _policy.Evaluate(
            Array.Empty<RuleEvaluation>(),
            AssessmentTime);

        Assert.Equal(AssessmentTime, assessment.AssessedAt);
    }

    [Fact]
    public void Constructor_ShouldRejectDeclineThresholdBelowReviewThreshold()
    {
        Assert.Throws<ArgumentException>(
            () => new RiskDecisionPolicy(
                reviewThreshold: 70,
                declineThreshold: 30));
    }

    [Fact]
    public void Constructor_ShouldRejectInvalidReviewThreshold()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new RiskDecisionPolicy(reviewThreshold: 0));
    }

    [Fact]
    public void Constructor_ShouldRejectInvalidDeclineThreshold()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new RiskDecisionPolicy(declineThreshold: 101));
    }

    [Fact]
    public void Evaluate_ShouldRejectNullRuleEvaluations()
    {
        Assert.Throws<ArgumentNullException>(
            () => _policy.Evaluate(null!, AssessmentTime));
    }

    private static RuleEvaluation TriggeredRule(int weight)
    {
        return new RuleEvaluation(
            DetectionRuleType.HighTransactionAmount,
            1,
            RuleEvaluationStatus.Triggered,
            weight,
            "Transaction exceeded the configured amount threshold.");
    }
}