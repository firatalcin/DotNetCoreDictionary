namespace ClinicFlow.Core.Appointments;

public class Appointment
{
    public int Id { get; set; }
    public int DoctorId { get; set; }
    public string PatientEmail { get; set; } = "";
    public DateTime Start { get; set; }
    public string Type { get; set; } = "";
    public decimal Price { get; set; }
    public decimal CancellationFee { get; set; }
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
}
