using ClinicFlow.Domain.Appointments;
using ClinicFlow.Domain.Pricing;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.UnitTests.Domain;

public class PricingTests
{
    private readonly List<IPricingStrategy> _strategies = new List<IPricingStrategy>
    {
        new FirstVisitPricing(),
        new ControlPricing(),
        new OnlinePricing(),
        new HomeVisitPricing()
    };

    [Theory]
    [InlineData(AppointmentType.First, 1500)]
    [InlineData(AppointmentType.Control, 750)]
    [InlineData(AppointmentType.Online, 1000)]
    [InlineData(AppointmentType.HomeVisit, 2000)]
    public void CalculatePrice_ReturnsPriceOfAppointmentType(AppointmentType type, int expectedAmount)
    {
        // Single: listede bu türe ait tam olarak bir strateji olmalı, yoksa hata fırlatır.
        IPricingStrategy strategy = _strategies.Single(s => s.Type == type);

        Assert.Equal(new Money(expectedAmount), strategy.CalculatePrice());
    }
}