using FinGuard.Application.Abstractions;
using FinGuard.Domain.Common;
using FinGuard.Domain.Risk;
using FinGuard.Domain.Risk.Rules;

namespace FinGuard.Application.Risk;

public sealed class AssessTransactionHandler
{
    private readonly ICustomerRiskDataProvider _riskDataProvider;
    private readonly RiskAssessmentEngine _assessmentEngine;
    private readonly TimeProvider _timeProvider;

    public AssessTransactionHandler(
        ICustomerRiskDataProvider riskDataProvider,
        RiskAssessmentEngine assessmentEngine,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(riskDataProvider);
        ArgumentNullException.ThrowIfNull(assessmentEngine);
        ArgumentNullException.ThrowIfNull(timeProvider);

        _riskDataProvider = riskDataProvider;
        _assessmentEngine = assessmentEngine;
        _timeProvider = timeProvider;
    }

    public async Task<AssessTransactionResult> HandleAsync(
        AssessTransactionCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        Validate(command);

        var history =
            await _riskDataProvider.GetCustomerRiskHistoryAsync(
                command.CustomerId,
                command.BeneficiaryId,
                command.OccurredAt,
                cancellationToken);

        ArgumentNullException.ThrowIfNull(history);

        var transactionContext = new TransactionRiskContext(
            new Money(command.AmountMinorUnits, command.Currency),
            history.AverageTransactionAmount,
            history.PreviousTransactionsInWindow,
            history.PreviousFailedTransactionsInWindow,
            history.IsNewBeneficiary,
            history.SecondsSincePreviousTransaction);

        var assessment = _assessmentEngine.Assess(
            transactionContext,
            _timeProvider.GetUtcNow());

        return new AssessTransactionResult(
            command.TransactionId,
            command.CustomerId,
            assessment.RiskScore,
            assessment.Decision,
            assessment.AssessedAt,
            assessment.RuleEvaluations);
    }

    private static void Validate(AssessTransactionCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.TransactionId))
            throw new ArgumentException(
                "Transaction ID is required.",
                nameof(command));

        if (string.IsNullOrWhiteSpace(command.CustomerId))
            throw new ArgumentException(
                "Customer ID is required.",
                nameof(command));

        if (string.IsNullOrWhiteSpace(command.BeneficiaryId))
            throw new ArgumentException(
                "Beneficiary ID is required.",
                nameof(command));

        if (command.AmountMinorUnits <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(command.AmountMinorUnits),
                "Transaction amount must be greater than zero.");

        if (string.IsNullOrWhiteSpace(command.Currency))
            throw new ArgumentException(
                "Currency is required.",
                nameof(command));
    }
}