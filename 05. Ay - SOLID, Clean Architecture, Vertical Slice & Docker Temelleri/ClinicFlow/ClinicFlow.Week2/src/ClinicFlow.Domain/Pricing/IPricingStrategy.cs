using ClinicFlow.Domain.Appointments;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Domain.Pricing;

// Her muayene türü kendi fiyatını bu sözleşmeye uyan bir sınıfla belirler.
public interface IPricingStrategy
{
    // Bu stratejinin hangi muayene türüne ait olduğu.
    AppointmentType Type { get; }

    Money CalculatePrice();
}