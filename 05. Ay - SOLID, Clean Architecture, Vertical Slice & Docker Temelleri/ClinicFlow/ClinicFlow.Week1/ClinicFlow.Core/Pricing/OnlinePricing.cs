namespace ClinicFlow.Core.Pricing;

// Online muayene: 1.000 TL
public class OnlinePricing : IPricingStrategy
{
    public string Type { get; } = "Online";

    public decimal CalculatePrice()
    {
        return 1000m;
    }
}