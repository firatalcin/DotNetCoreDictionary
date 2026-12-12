using ClinicFlow.Domain.Appointments;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Domain.Pricing;

// İlk muayene: 1.500 TL
public class FirstVisitPricing : IPricingStrategy
{
    public AppointmentType Type { get; } = AppointmentType.First;

    public Money CalculatePrice()
    {
        return new Money(1500m);
    }
}