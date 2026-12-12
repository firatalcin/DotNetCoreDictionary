using ClinicFlow.Domain.Appointments;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Domain.Pricing;

// Kontrol: 750 TL
public class ControlPricing : IPricingStrategy
{
    public AppointmentType Type { get; } = AppointmentType.Control;

    public Money CalculatePrice()
    {
        return new Money(750m);
    }
}