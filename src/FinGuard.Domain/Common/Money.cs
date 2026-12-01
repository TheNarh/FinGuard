namespace FinGuard.Domain.Common;

public readonly record struct Money
{
    public long MinorUnits { get; }
    public string Currency { get; }

    public Money(long minorUnits, string currency)
    {
        if (minorUnits < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minorUnits),
                "Money cannot have a negative amount.");
        }

        if (string.IsNullOrWhiteSpace(currency) ||
            currency.Length != 3 ||
            !currency.All(char.IsAsciiLetter))
        {
            throw new ArgumentException(
                "Currency must be a valid three-letter code.",
                nameof(currency));
        }

        MinorUnits = minorUnits;
        Currency = currency.ToUpperInvariant();
    }

    public bool IsGreaterThan(Money other)
    {
        EnsureSameCurrency(other);
        return MinorUnits > other.MinorUnits;
    }

    private void EnsureSameCurrency(Money other)
    {
        if (!string.Equals(Currency, other.Currency, StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                $"Cannot compare {Currency} with {other.Currency}.");
        }
    }
}
