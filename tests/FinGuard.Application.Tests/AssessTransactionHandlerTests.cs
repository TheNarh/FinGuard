using FinGuard.Application.Abstractions;
using FinGuard.Application.Risk;
using FinGuard.Domain.Common;
using FinGuard.Domain.Risk;
using FinGuard.Domain.Risk.Rules;

namespace FinGuard.Application.Tests;

public sealed class AssessTransactionHandlerTests
{
    private static readonly DateTimeOffset AssessedAt =
        new(2026, 12, 2, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task HandleAsync_WhenBeneficiaryIsNew_ReturnsRiskAssessment()
    {
        var provider = new FakeCustomerRiskDataProvider(
            new CustomerRiskHistory(
                new Money(10_000, "GHS"),
                2,
                0,
                true,
                300));

        var handler = CreateHandler(provider);

        var command = new AssessTransactionCommand(
            "TX-001",
            "CUS-001",
            "BEN-001",
            5_000,
            "GHS",
            AssessedAt.AddMinutes(-1));

        var result = await handler.HandleAsync(command);

        Assert.Equal("TX-001", result.TransactionId);
        Assert.Equal("CUS-001", result.CustomerId);
        Assert.Equal(10, result.RiskScore);
        Assert.Equal(RiskDecision.Approve, result.Decision);
        Assert.Equal(AssessedAt, result.AssessedAt);

        Assert.Single(result.RuleEvaluations);
        Assert.Equal(
            RuleEvaluationStatus.Triggered,
            result.RuleEvaluations[0].Status);
    }

    [Fact]
    public async Task HandleAsync_WhenBeneficiaryIsNotNew_DoesNotTriggerRule()
    {
        var provider = new FakeCustomerRiskDataProvider(
            new CustomerRiskHistory(
                new Money(10_000, "GHS"),
                2,
                0,
                false,
                300));

        var handler = CreateHandler(provider);

        var command = CreateValidCommand();

        var result = await handler.HandleAsync(command);

        Assert.Equal(0, result.RiskScore);
        Assert.Equal(RiskDecision.Approve, result.Decision);

        Assert.Equal(
            RuleEvaluationStatus.NotTriggered,
            result.RuleEvaluations[0].Status);
    }

    [Fact]
    public async Task HandleAsync_WhenRequestIsInvalid_ThrowsWithoutFetchingHistory()
    {
        var provider = new FakeCustomerRiskDataProvider(
            new CustomerRiskHistory(
                null,
                0,
                0,
                false,
                null));

        var handler = CreateHandler(provider);

        var command = CreateValidCommand() with
        {
            AmountMinorUnits = 0
        };

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => handler.HandleAsync(command));

        Assert.False(provider.WasCalled);
    }

    [Fact]
    public async Task HandleAsync_PassesCustomerAndBeneficiaryToProvider()
    {
        var provider = new FakeCustomerRiskDataProvider(
            new CustomerRiskHistory(
                null,
                0,
                0,
                false,
                null));

        var handler = CreateHandler(provider);
        var command = CreateValidCommand();

        await handler.HandleAsync(command);

        Assert.True(provider.WasCalled);
        Assert.Equal(command.CustomerId, provider.CustomerId);
        Assert.Equal(command.BeneficiaryId, provider.BeneficiaryId);
        Assert.Equal(command.OccurredAt, provider.TransactionTime);
    }

    private static AssessTransactionHandler CreateHandler(
        FakeCustomerRiskDataProvider provider)
    {
        var ruleDefinition = new RiskRuleDefinition(
            DetectionRuleType.NewBeneficiary,
            version: 1,
            enabled: true,
            weight: 10);

        var rules = new IRiskRule[]
        {
            new NewBeneficiaryRule(ruleDefinition)
        };

        var engine = new RiskAssessmentEngine(
            rules,
            new RiskDecisionPolicy());

        return new AssessTransactionHandler(
            provider,
            engine,
            new FixedTimeProvider(AssessedAt));
    }

    private static AssessTransactionCommand CreateValidCommand()
    {
        return new AssessTransactionCommand(
            "TX-001",
            "CUS-001",
            "BEN-001",
            5_000,
            "GHS",
            AssessedAt.AddMinutes(-1));
    }

    private sealed class FakeCustomerRiskDataProvider(
        CustomerRiskHistory history) : ICustomerRiskDataProvider
    {
        public bool WasCalled { get; private set; }

        public string? CustomerId { get; private set; }

        public string? BeneficiaryId { get; private set; }

        public DateTimeOffset? TransactionTime { get; private set; }

        public Task<CustomerRiskHistory> GetCustomerRiskHistoryAsync(
            string customerId,
            string beneficiaryId,
            DateTimeOffset transactionTime,
            CancellationToken cancellationToken)
        {
            WasCalled = true;
            CustomerId = customerId;
            BeneficiaryId = beneficiaryId;
            TransactionTime = transactionTime;

            return Task.FromResult(history);
        }
    }

    private sealed class FixedTimeProvider(
        DateTimeOffset utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => utcNow;
    }
}