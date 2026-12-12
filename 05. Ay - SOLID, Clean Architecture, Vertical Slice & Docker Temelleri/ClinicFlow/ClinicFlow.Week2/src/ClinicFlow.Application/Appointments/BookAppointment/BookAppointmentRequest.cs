using ClinicFlow.Domain.Appointments;

namespace ClinicFlow.Application.Appointments.BookAppointment;

// Start, kliniğin yerel saatidir: "2026-12-15T10:00:00"
public record BookAppointmentRequest(
    int DoctorId,
    int PatientId,
    DateTime Start,
    AppointmentType Type);