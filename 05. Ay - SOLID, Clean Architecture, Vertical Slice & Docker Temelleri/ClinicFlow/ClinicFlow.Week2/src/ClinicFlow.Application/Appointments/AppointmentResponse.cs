using ClinicFlow.Domain.Appointments;

namespace ClinicFlow.Application.Appointments;

public record AppointmentResponse(
    int Id,
    int DoctorId,
    int PatientId,
    DateTime Start,
    DateTime End,
    AppointmentType Type,
    AppointmentStatus Status,
    decimal Price,
    decimal CancellationFee)
{
    public static AppointmentResponse From(Appointment appointment)
    {
        return new AppointmentResponse(
            appointment.Id,
            appointment.DoctorId,
            appointment.PatientId,
            appointment.Slot.Start,
            appointment.Slot.End,
            appointment.Type,
            appointment.Status,
            appointment.Price.Amount,
            appointment.CancellationFee.Amount);
    }
}