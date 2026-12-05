namespace ClinicFlow.Core.Pricing;

// Kontrol muayenesi: 750 TL
public class ControlPricing : IPricingStrategy
{
    public string Type { get; } = "Control";

    public decimal CalculatePrice()
    {
        return 750m;
    }
}