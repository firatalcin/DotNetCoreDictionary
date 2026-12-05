namespace ClinicFlow.Core.Pricing;

// İlk muayene: 1.500 TL
public class FirstVisitPricing : IPricingStrategy
{
    public string Type { get; } = "First";

    public decimal CalculatePrice()
    {
        return 1500m;
    }
}