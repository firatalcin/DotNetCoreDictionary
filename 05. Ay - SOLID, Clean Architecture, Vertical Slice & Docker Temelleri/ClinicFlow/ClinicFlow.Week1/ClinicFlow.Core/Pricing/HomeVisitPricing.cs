namespace ClinicFlow.Core.Pricing;

// Ev ziyareti: 2.000 TL
public class HomeVisitPricing : IPricingStrategy
{
    public string Type { get; } = "HomeVisit";

    public decimal CalculatePrice()
    {
        return 2000m;
    }
}