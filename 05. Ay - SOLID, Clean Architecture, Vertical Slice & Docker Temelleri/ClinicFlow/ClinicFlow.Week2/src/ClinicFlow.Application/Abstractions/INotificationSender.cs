using ClinicFlow.Domain.ValueObjects;

namespace ClinicFlow.Application.Abstractions;

// Hastaya mesaj gönderen her şeyin (e-posta, SMS, console...) uyması gereken sözleşme.
public interface INotificationSender
{
    Task SendAsync(Email to, string subject, string body, CancellationToken cancellationToken);
}