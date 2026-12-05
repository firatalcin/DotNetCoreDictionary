namespace ClinicFlow.Core.Notifications;

// Hastaya mesaj gönderen her şeyin (e-posta, SMS, console...) uyması gereken sözleşme.
public interface INotificationSender
{
    void Send(string to, string subject, string body);
}
