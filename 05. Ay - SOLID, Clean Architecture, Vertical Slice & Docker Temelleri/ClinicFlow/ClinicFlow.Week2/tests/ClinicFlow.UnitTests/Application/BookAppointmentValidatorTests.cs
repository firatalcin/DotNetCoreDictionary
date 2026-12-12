using ClinicFlow.Application.Appointments.BookAppointment;
using ClinicFlow.Domain.Appointments;
using FluentValidation.Results;
namespace ClinicFlow.UnitTests.Application;

public class BookAppointmentValidatorTests
{
    private static readonly BookAppointmentRequest ValidRequest = new BookAppointmentRequest(
        DoctorId: 1,
        PatientId: 1,
        Start: new DateTime(2026, 12, 8, 10, 0, 0),
        Type: AppointmentType.First);

    private readonly BookAppointmentValidator _validator = new BookAppointmentValidator();

    [Fact]
    public void Validate_ValidRequest_HasNoErrors()
    {
        ValidationResult result = _validator.Validate(ValidRequest);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyRequest_ReportsEveryField()
    {
        // default: bir tipin atanmamış hali. int için 0, DateTime için 01.01.0001, enum için 0.
        BookAppointmentRequest emptyRequest = new BookAppointmentRequest(default, default, default, default);

        ValidationResult result = _validator.Validate(emptyRequest);

        string[] messages = result.Errors.Select(error => error.ErrorMessage).ToArray();
        string[] expected =
        {
            "Doktor seçilmeli",
            "Hasta seçilmeli",
            "Randevu saati girilmeli",
            "Bilinmeyen muayene türü"
        };
        Assert.Equal(expected, messages);
    }

    [Fact]
    public void Validate_StartWithTimeZone_IsRejected()
    {
        DateTime utcStart = new DateTime(2026, 12, 8, 10, 0, 0, DateTimeKind.Utc);
        BookAppointmentRequest request = ValidRequest with { Start = utcStart };

        ValidationResult result = _validator.Validate(request);

        ValidationFailure error = Assert.Single(result.Errors);
        Assert.Equal("Randevu saati saat dilimi olmadan girilmeli", error.ErrorMessage);
    }
}