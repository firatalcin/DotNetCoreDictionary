using ClinicFlow.Domain.Common;

namespace ClinicFlow.Domain.Doctors;

public class Doctor
{
    public int Id { get; private set; }
    public string FullName { get; private set; }

    public Doctor(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new DomainException("Doktor adı boş olamaz");

        FullName = fullName;
    }
}