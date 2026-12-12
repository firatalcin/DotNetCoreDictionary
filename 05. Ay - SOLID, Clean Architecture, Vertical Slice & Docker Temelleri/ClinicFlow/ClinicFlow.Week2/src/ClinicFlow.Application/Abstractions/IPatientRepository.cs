using ClinicFlow.Domain.Patients;

namespace ClinicFlow.Application.Abstractions;

public interface IPatientRepository
{
    // Bulamazsa null döndürür.
    Task<Patient?> GetByIdAsync(int id, CancellationToken cancellationToken);
}