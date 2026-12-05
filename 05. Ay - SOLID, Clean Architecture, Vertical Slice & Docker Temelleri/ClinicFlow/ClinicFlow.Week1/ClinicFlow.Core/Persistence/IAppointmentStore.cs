using ClinicFlow.Core.Appointments;

namespace ClinicFlow.Core.Persistence;

// Randevuların nerede saklandığını (liste, veritabanı...) gizleyen sözleşme.
public interface IAppointmentStore
{
    // Randevuyu kaydeder ve ona yeni bir Id verir.
    void Add(Appointment appointment);

    // Bulamazsa null döndürür.
    Appointment? GetById(int id);

    // Doktorun bu saatte iptal edilmemiş bir randevusu var mı?
    bool IsSlotTaken(int doctorId, DateTime start);

    IReadOnlyList<Appointment> GetAll();
}
