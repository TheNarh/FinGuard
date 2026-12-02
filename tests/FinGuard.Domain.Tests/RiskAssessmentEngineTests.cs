using FinGuard.Domain.Common;
using FinGuard.Domain.Risk;
using FinGuard.Domain.Risk.Rules;

namespace FinGuard.Domain.Tests;

public sealed class RiskAssessmentEngineTests
{
    private static readonly DateTimeOffset AssessmentTime =
        new(2026, 12, 2, 9, 0, 0, TimeSpan.Zero);

    private static RiskRuleDefinition Definition(
        DetectionRuleType type,
        int weight = 20,
        bool enabled = true)
    {
        return new RiskRuleDefinition(type, 1, enabled, weight);
    }

    private static TransactionRiskContext Context(
        long amount = 10_000,
        long? average = 5_000,
        bool newBeneficiary = true)
    {
        return new TransactionRiskContext(
            new Money(amount, "GHS"),
            average is null ? null : new Money(average.Value, "GHS"),
            previousTransactionsInWindow: 0,
            previousFailedTransactionsInWindow: 0,
            isNewBeneficiary: newBeneficiary,
            secondsSincePreviousTransaction: null);
    }

    [Fact]
    public void Assess_ShouldExecuteAllConfiguredRules()
    {
        var rules = new IRiskRule[]
        {
            new NewBeneficiaryRule(
                Definition(DetectionRuleType.NewBeneficiary, 10)),

            new HighTransactionAmountRule(
                Definition(DetectionRuleType.HighTransactionAmount, 20),
                new Money(5_000, "GHS"))
        };

        var engine = new RiskAssessmentEngine(
            rules,
            new RiskDecisionPolicy());

        var assessment = engine.Assess(Context(), AssessmentTime);

        Assert.Equal(30, assessment.RiskScore);
        Assert.Equal(RiskDecision.Review, assessment.Decision);
        Assert.Equal(2, assessment.RuleEvaluations.Count);

        Assert.All(
            assessment.RuleEvaluations,
            evaluation => Assert.Equal(
                RuleEvaluationStatus.Triggered,
                evaluation.Status));
    }

    [Fact]
    public void Assess_ShouldRequireReviewWhenAnEnabledRuleCannotEvaluate()
    {
        var rules = new IRiskRule[]
        {
            new UnusualSpendingRule(
                Definition(DetectionRuleType.UnusualSpending),
                averageMultiplier: 3)
        };

        var engine = new RiskAssessmentEngine(
            rules,
            new RiskDecisionPolicy());

        var assessment = engine.Assess(
            Context(average: null),
            AssessmentTime);

        Assert.Equal(0, assessment.RiskScore);
        Assert.Equal(RiskDecision.Review, assessment.Decision);
    }

    [Fact]
    public void Assess_ShouldIgnoreDisabledRulesWhenCheckingCompleteness()
    {
        var rules = new IRiskRule[]
        {
            new NewBeneficiaryRule(
                Definition(
                    DetectionRuleType.NewBeneficiary,
                    enabled: false)),

            new HighTransactionAmountRule(
                Definition(DetectionRuleType.HighTransactionAmount),
                new Money(20_000, "GHS"))
        };

        var engine = new RiskAssessmentEngine(
            rules,
            new RiskDecisionPolicy());

        var assessment = engine.Assess(Context(), AssessmentTime);

        Assert.Equal(0, assessment.RiskScore);
        Assert.Equal(RiskDecision.Approve, assessment.Decision);

        Assert.Contains(
            assessment.RuleEvaluations,
            evaluation => !evaluation.IsEnabled);
    }

    [Fact]
    public void Constructor_ShouldRejectEmptyRuleCollection()
    {
        Assert.Throws<ArgumentException>(
            () => new RiskAssessmentEngine(
                Array.Empty<IRiskRule>(),
                new RiskDecisionPolicy()));
    }

    [Fact]
    public void Constructor_ShouldRejectDuplicateRuleTypes()
    {
        var rules = new IRiskRule[]
        {
            new NewBeneficiaryRule(
                Definition(DetectionRuleType.NewBeneficiary)),

            new NewBeneficiaryRule(
                new RiskRuleDefinition(
                    DetectionRuleType.NewBeneficiary,
                    2,
                    true,
                    15))
        };

        Assert.Throws<ArgumentException>(
            () => new RiskAssessmentEngine(
                rules,
                new RiskDecisionPolicy()));
    }

    [Fact]
    public void Assess_ShouldRejectWhenAllRulesAreDisabled()
    {
        var rules = new IRiskRule[]
        {
            new NewBeneficiaryRule(
                Definition(
                    DetectionRuleType.NewBeneficiary,
                    enabled: false))
        };

        var engine = new RiskAssessmentEngine(
            rules,
            new RiskDecisionPolicy());

        Assert.Throws<InvalidOperationException>(
            () => engine.Assess(Context(), AssessmentTime));
    }

    [Fact]
    public void Assess_ShouldRejectNullContext()
    {
        var rules = new IRiskRule[]
        {
            new NewBeneficiaryRule(
                Definition(DetectionRuleType.NewBeneficiary))
        };

        var engine = new RiskAssessmentEngine(
            rules,
            new RiskDecisionPolicy());

        Assert.Throws<ArgumentNullException>(
            () => engine.Assess(null!, AssessmentTime));
    }
}