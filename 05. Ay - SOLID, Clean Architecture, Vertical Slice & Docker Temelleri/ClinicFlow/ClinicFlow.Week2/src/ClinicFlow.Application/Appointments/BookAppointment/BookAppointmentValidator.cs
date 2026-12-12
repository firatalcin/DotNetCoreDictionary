using FluentValidation;

namespace ClinicFlow.Application.Appointments.BookAppointment;

// İsteğin eksiksiz ve okunabilir olduğunu kontrol eder. İş kuralları burada değil, Domain'dedir.
public class BookAppointmentValidator : AbstractValidator<BookAppointmentRequest>
{
    public BookAppointmentValidator()
    {
        RuleFor(request => request.DoctorId)
            .GreaterThan(0).WithMessage("Doktor seçilmeli");

        RuleFor(request => request.PatientId)
            .GreaterThan(0).WithMessage("Hasta seçilmeli");

        RuleFor(request => request.Start)
            .NotEmpty().WithMessage("Randevu saati girilmeli")
            .Must(HasNoTimeZone).WithMessage("Randevu saati saat dilimi olmadan girilmeli");

        RuleFor(request => request.Type)
            .IsInEnum().WithMessage("Bilinmeyen muayene türü");
    }

    // "10:00Z" gibi bir değer başka bir saat dilimini anlatır, klinik saati sanılırsa randevu kayar.
    private static bool HasNoTimeZone(DateTime start)
    {
        return start.Kind == DateTimeKind.Unspecified;
    }
}