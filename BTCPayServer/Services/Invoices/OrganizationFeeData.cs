using BTCPayServer.Services;

namespace BTCPayServer.Services.Invoices;

public class OrganizationFeeData
{
    public string Label { get; set; } = VastMindBranding.FeeLabel;
    public decimal Subtotal { get; set; }
    public decimal Percent { get; set; }
    public decimal PercentAmount { get; set; }
    public decimal FixedAmount { get; set; }
    public string FixedCurrency { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; }
}
