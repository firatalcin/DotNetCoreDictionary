using ClinicFlow.Domain.Appointments;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Domain.Pricing;

// Online: 1.000 TL
public class OnlinePricing : IPricingStrategy
{
    public AppointmentType Type { get; } = AppointmentType.Online;

    public Money CalculatePrice()
    {
        return new Money(1000m);
    }
}