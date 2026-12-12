using ClinicFlow.Domain.Appointments;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Application.Abstractions;

// Randevuların nerede saklandığını gizleyen sözleşme.
public interface IAppointmentRepository
{
    // Bulamazsa null döndürür.
    Task<Appointment?> GetByIdAsync(int id, CancellationToken cancellationToken);

    // Doktorun bu slotta iptal edilmemiş bir randevusu var mı?
    Task<bool> IsSlotTakenAsync(int doctorId, TimeSlot slot, CancellationToken cancellationToken);

    // Yeni randevuyu eklenecekler listesine alır. Kayıt SaveChangesAsync ile olur.
    void Add(Appointment appointment);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}