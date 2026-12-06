using BTCPayServer.Services.Invoices;
using Xunit;

namespace BTCPayServer.Tests;

public class OrganizationFeeTests
{
    [Fact]
    public void DefaultRatesAddNothing()
    {
        var fee = OrganizationFeeCalculator.TryCalculate(25m, "USD", 2, 0m, 0m, null, null, decimal.MaxValue);
        Assert.Null(fee);
    }

    [Fact]
    public void PercentAndFixedAmountAreAddedInTheInvoiceCurrency()
    {
        var fee = OrganizationFeeCalculator.TryCalculate(100m, "USD", 2, 2.5m, 0.30m, null, null, decimal.MaxValue);

        Assert.NotNull(fee);
        Assert.Equal("VastMind fee", fee.Label);
        Assert.Equal(100m, fee.Subtotal);
        Assert.Equal(2.50m, fee.PercentAmount);
        Assert.Equal(0.30m, fee.FixedAmount);
        Assert.Equal(2.80m, fee.Amount);
        Assert.Equal("USD", fee.Currency);
    }

    [Fact]
    public void FixedAmountInAnotherCurrencyUsesTheSuppliedRate()
    {
        var fee = OrganizationFeeCalculator.TryCalculate(10m, "EUR", 2, 0m, 1m, "USD", 0.90m, decimal.MaxValue);

        Assert.Equal(0.90m, fee.Amount);
        Assert.Equal(0.90m, fee.FixedAmount);
        Assert.Equal("USD", fee.FixedCurrency);
        Assert.Equal("EUR", fee.Currency);
    }

    [Fact]
    public void MissingCrossCurrencyRateIsRejected()
    {
        Assert.Throws<System.InvalidOperationException>(() =>
            OrganizationFeeCalculator.TryCalculate(10m, "EUR", 2, 0m, 1m, "USD", null, decimal.MaxValue));
    }
}
