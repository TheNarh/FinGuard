namespace FinGuard.Domain.Risk.Rules;

public sealed class NewBeneficiaryRule : RiskRuleBase
{
    public NewBeneficiaryRule(RiskRuleDefinition definition)
        : base(definition, DetectionRuleType.NewBeneficiary)
    {
    }

    protected override (
        RuleEvaluationStatus Status,
        string Explanation) EvaluateCore(
            TransactionRiskContext context)
    {
        if (context.IsNewBeneficiary)
        {
            return (
                RuleEvaluationStatus.Triggered,
                "Customer is transferring money to a beneficiary they have not paid before.");
        }

        return (
            RuleEvaluationStatus.NotTriggered,
            "Beneficiary has previously received a transaction from this customer.");
    }
}