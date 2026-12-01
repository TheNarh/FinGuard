using FinGuard.Domain.Common;
using FinGuard.Domain.Risk;
using FinGuard.Domain.Risk.Rules;

namespace FinGuard.Domain.Tests;

public class FraudDetectionRuleTests
{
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
        int previousTransactions = 0,
        int previousFailures = 0,
        bool newBeneficiary = false,
        int? secondsSincePrevious = 300)
    {
        return new TransactionRiskContext(
            new Money(amount, "GHS"),
            average is null ? null : new Money(average.Value, "GHS"),
            previousTransactions,
            previousFailures,
            newBeneficiary,
            secondsSincePrevious);
    }

    [Fact]
    public void HighAmount_TriggersWhenAmountExceedsThreshold()
    {
        var rule = new HighTransactionAmountRule(
            Definition(DetectionRuleType.HighTransactionAmount),
            new Money(5_000, "GHS"));

        var result = rule.Evaluate(Context(amount: 10_000));

        Assert.Equal(RuleEvaluationStatus.Triggered, result.Status);
        Assert.Equal(20, result.WeightApplied);
    }

    [Fact]
    public void HighAmount_DoesNotTriggerAtThreshold()
    {
        var rule = new HighTransactionAmountRule(
            Definition(DetectionRuleType.HighTransactionAmount),
            new Money(5_000, "GHS"));

        var result = rule.Evaluate(Context(amount: 5_000));

        Assert.Equal(RuleEvaluationStatus.NotTriggered, result.Status);
        Assert.Equal(0, result.WeightApplied);
    }

    [Fact]
    public void Velocity_TriggersWhenTransactionLimitIsExceeded()
    {
        var rule = new TransactionVelocityRule(
            Definition(DetectionRuleType.TransactionVelocity),
            maximumTransactions: 5);

        var result = rule.Evaluate(
            Context(previousTransactions: 5));

        Assert.Equal(RuleEvaluationStatus.Triggered, result.Status);
    }

    [Fact]
    public void Velocity_DoesNotTriggerWithinLimit()
    {
        var rule = new TransactionVelocityRule(
            Definition(DetectionRuleType.TransactionVelocity),
            maximumTransactions: 5);

        var result = rule.Evaluate(
            Context(previousTransactions: 4));

        Assert.Equal(RuleEvaluationStatus.NotTriggered, result.Status);
    }

    [Fact]
    public void UnusualSpending_TriggersWhenAmountExceedsAverageMultiplier()
    {
        var rule = new UnusualSpendingRule(
            Definition(DetectionRuleType.UnusualSpending),
            averageMultiplier: 3);

        var result = rule.Evaluate(
            Context(amount: 20_000, average: 5_000));

        Assert.Equal(RuleEvaluationStatus.Triggered, result.Status);
    }

    [Fact]
    public void UnusualSpending_IsNotEvaluatedWithoutHistory()
    {
        var rule = new UnusualSpendingRule(
            Definition(DetectionRuleType.UnusualSpending),
            averageMultiplier: 3);

        var result = rule.Evaluate(
            Context(average: null));

        Assert.Equal(RuleEvaluationStatus.NotEvaluated, result.Status);
        Assert.Equal(0, result.WeightApplied);
    }

    [Fact]
    public void NewBeneficiary_TriggersForNewBeneficiary()
    {
        var rule = new NewBeneficiaryRule(
            Definition(DetectionRuleType.NewBeneficiary, weight: 10));

        var result = rule.Evaluate(
            Context(newBeneficiary: true));

        Assert.Equal(RuleEvaluationStatus.Triggered, result.Status);
        Assert.Equal(10, result.WeightApplied);
    }

    [Fact]
    public void FailedTransactions_TriggersAtConfiguredMinimum()
    {
        var rule = new RepeatedFailedTransactionsRule(
            Definition(DetectionRuleType.RepeatedFailedTransactions),
            minimumPreviousFailures: 3);

        var result = rule.Evaluate(
            Context(previousFailures: 3));

        Assert.Equal(RuleEvaluationStatus.Triggered, result.Status);
    }

    [Fact]
    public void RapidTransfers_TriggersWithinConfiguredTimeGap()
    {
        var rule = new RapidSuccessiveTransfersRule(
            Definition(DetectionRuleType.RapidSuccessiveTransfers),
            maximumGapSeconds: 60);

        var result = rule.Evaluate(
            Context(secondsSincePrevious: 20));

        Assert.Equal(RuleEvaluationStatus.Triggered, result.Status);
    }

    [Fact]
    public void RapidTransfers_IsNotEvaluatedWithoutPreviousTransaction()
    {
        var rule = new RapidSuccessiveTransfersRule(
            Definition(DetectionRuleType.RapidSuccessiveTransfers),
            maximumGapSeconds: 60);

        var result = rule.Evaluate(
            Context(secondsSincePrevious: null));

        Assert.Equal(RuleEvaluationStatus.NotEvaluated, result.Status);
    }

    [Fact]
    public void DisabledRule_IsNotEvaluated()
    {
        var rule = new NewBeneficiaryRule(
            Definition(
                DetectionRuleType.NewBeneficiary,
                enabled: false));

        var result = rule.Evaluate(
            Context(newBeneficiary: true));

        Assert.Equal(RuleEvaluationStatus.NotEvaluated, result.Status);
        Assert.Equal(0, result.WeightApplied);
        Assert.Equal("Rule is disabled.", result.Explanation);
    }

    [Fact]
    public void Rules_PreserveTheirConfiguredVersion()
    {
        var definition = new RiskRuleDefinition(
            DetectionRuleType.NewBeneficiary,
            version: 3,
            enabled: true,
            weight: 10);

        var rule = new NewBeneficiaryRule(definition);

        var result = rule.Evaluate(
            Context(newBeneficiary: true));

        Assert.Equal(3, result.RuleVersion);
    }
}