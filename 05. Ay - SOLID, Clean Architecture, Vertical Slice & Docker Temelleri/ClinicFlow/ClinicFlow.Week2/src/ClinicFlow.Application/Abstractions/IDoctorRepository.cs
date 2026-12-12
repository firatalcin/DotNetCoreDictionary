namespace ClinicFlow.Application.Abstractions;

public interface IDoctorRepository
{
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);
}