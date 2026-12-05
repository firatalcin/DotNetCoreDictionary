using ClinicFlow.Core.Appointments;

namespace ClinicFlow.Core.Cancellation;

// Bir randevu iptal edildiğinde ne kadar ücret kesileceğine karar veren sözleşme.
public interface ICancellationPolicy
{
    decimal CalculateFee(Appointment appointment, DateTime now);
}