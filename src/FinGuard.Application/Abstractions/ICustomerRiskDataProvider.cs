namespace FinGuard.Application.Abstractions;

public interface ICustomerRiskDataProvider
{
    Task<CustomerRiskHistory> GetCustomerRiskHistoryAsync(
        string customerId,
        string beneficiaryId,
        DateTimeOffset transactionTime,
        CancellationToken cancellationToken);
}