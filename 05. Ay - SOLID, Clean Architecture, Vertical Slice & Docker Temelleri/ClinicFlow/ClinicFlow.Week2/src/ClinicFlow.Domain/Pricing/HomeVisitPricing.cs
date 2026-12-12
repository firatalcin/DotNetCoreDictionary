using ClinicFlow.Domain.Appointments;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Domain.Pricing;

// Ev ziyareti: 2.000 TL
public class HomeVisitPricing : IPricingStrategy
{
    public AppointmentType Type { get; } = AppointmentType.HomeVisit;

    public Money CalculatePrice()
    {
        return new Money(2000m);
    }
}