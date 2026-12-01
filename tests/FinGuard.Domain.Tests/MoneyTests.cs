using FinGuard.Domain.Common;

namespace FinGuard.Domain.Tests;

public sealed class MoneyTests
{
    [Fact]
    public void Constructor_ShouldPreserveMinorUnits()
    {
        var money = new Money(12550, "GHS");

        Assert.Equal(12550, money.MinorUnits);
        Assert.Equal("GHS", money.Currency);
    }

    [Fact]
    public void Constructor_ShouldNormalizeCurrencyToUppercase()
    {
        var money = new Money(12550, "ghs");

        Assert.Equal("GHS", money.Currency);
    }

    [Fact]
    public void Constructor_ShouldRejectNegativeAmount()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new Money(-100, "GHS"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("GH")]
    [InlineData("GHSS")]
    [InlineData("12A")]
    public void Constructor_ShouldRejectInvalidCurrency(string currency)
    {
        Assert.Throws<ArgumentException>(
            () => new Money(100, currency));
    }

    [Fact]
    public void IsGreaterThan_ShouldCompareAmountsInSameCurrency()
    {
        var first = new Money(800000, "GHS");
        var second = new Money(15000, "GHS");

        Assert.True(first.IsGreaterThan(second));
    }

    [Fact]
    public void IsGreaterThan_ShouldRejectDifferentCurrencies()
    {
        var cedis = new Money(800000, "GHS");
        var dollars = new Money(15000, "USD");

        Assert.Throws<InvalidOperationException>(
            () => cedis.IsGreaterThan(dollars));
    }
}
