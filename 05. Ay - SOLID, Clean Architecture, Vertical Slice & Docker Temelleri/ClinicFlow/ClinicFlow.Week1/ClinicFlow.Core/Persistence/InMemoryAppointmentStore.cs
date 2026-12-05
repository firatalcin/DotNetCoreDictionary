using ClinicFlow.Core.Appointments;

namespace ClinicFlow.Core.Persistence;

// Randevuları bellekteki bir listede tutar. Program kapanınca veriler silinir.
public class InMemoryAppointmentStore : IAppointmentStore
{
    private readonly List<Appointment> _appointments = new();
    private int _nextId = 1;

    public void Add(Appointment appointment)
    {
        // Id'yi liste uzunluğundan değil ayrı bir sayaçtan veriyoruz: kayıt silinse bile aynı Id iki kez verilmez.
        appointment.Id = _nextId;
        _nextId++;
        _appointments.Add(appointment);
    }

    public IReadOnlyList<Appointment> GetAll()
    {
        // Listenin kendisini değil, salt okunur bir görünümünü veriyoruz: dışarıdan Add/Remove yapılamaz.
        return _appointments.AsReadOnly();
    }

    public Appointment? GetById(int id)
    {
        return _appointments.FirstOrDefault(a => a.Id == id);
    }

    public bool IsSlotTaken(int doctorId, DateTime start)
    {
        return _appointments.Any(a =>
            a.DoctorId == doctorId &&
            a.Start == start &&
            a.Status != AppointmentStatus.Cancelled);
    }
}
