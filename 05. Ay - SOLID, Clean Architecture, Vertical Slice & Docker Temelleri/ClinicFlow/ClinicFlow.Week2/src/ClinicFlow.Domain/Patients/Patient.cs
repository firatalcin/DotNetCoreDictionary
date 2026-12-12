using ClinicFlow.Domain.Common;
using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Domain.Patients;

public class Patient
{
    public int Id { get; private set; }
    public string FullName { get; private set; }
    public Email Email { get; private set; }

    public Patient(string fullName, Email email)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new DomainException("Hasta adı boş olamaz");

        FullName = fullName;
        Email = email;
    }
}