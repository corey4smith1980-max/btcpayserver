using System;
using BTCPayServer.Services;

namespace BTCPayServer.Services.Invoices;

public static class OrganizationFeeCalculator
{
    public static OrganizationFeeData TryCalculate(
        decimal subtotal,
        string invoiceCurrency,
        int decimalDigits,
        decimal percent,
        decimal fixedAmount,
        string fixedCurrency,
        decimal? unitsOfInvoiceCurrencyPerFixedUnit,
        decimal maxAmount)
    {
        if (percent < 0m)
            percent = 0m;
        if (percent > 100m)
            percent = 100m;
        if (fixedAmount < 0m)
            fixedAmount = 0m;
        if (percent == 0m && fixedAmount == 0m)
            return null;

        invoiceCurrency = invoiceCurrency?.Trim().ToUpperInvariant();
        fixedCurrency = string.IsNullOrWhiteSpace(fixedCurrency)
            ? invoiceCurrency
            : fixedCurrency.Trim().ToUpperInvariant();

        var percentAmount = Round(subtotal * percent / 100m, decimalDigits);
        decimal fixedInInvoice;
        if (fixedAmount == 0m)
            fixedInInvoice = 0m;
        else if (string.Equals(fixedCurrency, invoiceCurrency, StringComparison.OrdinalIgnoreCase))
            fixedInInvoice = Round(fixedAmount, decimalDigits);
        else if (unitsOfInvoiceCurrencyPerFixedUnit is null)
            throw new InvalidOperationException($"A rate from {fixedCurrency} to {invoiceCurrency} is required for the VastMind fixed fee.");
        else
            fixedInInvoice = Round(fixedAmount * unitsOfInvoiceCurrencyPerFixedUnit.Value, decimalDigits);

        var fee = percentAmount + fixedInInvoice;
        if (fee <= 0m)
            return null;

        var total = subtotal + fee;
        if (total > maxAmount)
        {
            total = maxAmount;
            fee = total - subtotal;
        }
        if (fee <= 0m)
            return null;

        return new OrganizationFeeData
        {
            Label = VastMindBranding.FeeLabel,
            Subtotal = subtotal,
            Percent = percent,
            PercentAmount = percentAmount,
            FixedAmount = fixedInInvoice,
            FixedCurrency = fixedCurrency,
            Amount = fee,
            Currency = invoiceCurrency
        };
    }

    private static decimal Round(decimal value, int digits)
    {
        if (digits < 0)
            digits = 0;
        if (digits > 8)
            digits = 8;
        return decimal.Round(value, digits, MidpointRounding.AwayFromZero);
    }
}
