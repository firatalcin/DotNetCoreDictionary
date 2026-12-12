using ClinicFlow.Domain.Appointments;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Domain.Cancellation;

// Bir randevu iptal edildiğinde ne kadar ücret kesileceğine karar veren sözleşme.
public interface ICancellationPolicy
{
    Money CalculateFee(Appointment appointment, DateTime now);
}