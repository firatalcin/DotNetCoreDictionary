namespace ClinicFlow.Core
{
    public class AppointmentManager
    {
        public static List<Appointment> Appointments = new();

        public string Book(int doctorId, string patientEmail, DateTime start, string type)
        {
            if (!patientEmail.Contains("@")) return "Geçersiz e-posta";
            if (start < DateTime.Now) return "Geçmişe randevu alınamaz";
            if (start.Hour < 9 || start.Hour >= 17) return "Mesai dışı";
            if (start.Minute % 30 != 0) return "Randevular 30 dakikalık slotlara alınır";

            foreach (var a in Appointments)
                if (a.DoctorId == doctorId && a.Start == start && a.Status != "Cancelled")
                    return "Doktor bu saatte dolu";

            decimal price;
            switch (type)
            {
                case "First": price = 1500; break;
                case "Control": price = 750; break;
                case "Online": price = 1000; break;
                default: return "Bilinmeyen muayene türü";
            }

            var appointment = new Appointment
            {
                Id = Appointments.Count + 1,
                DoctorId = doctorId,
                PatientEmail = patientEmail,
                Start = start,
                Type = type,
                Price = price,
                Status = "Scheduled"
            };
            Appointments.Add(appointment);

            // var smtp = new SmtpClient("smtp.clinic.local");
            // smtp.Send("noreply@clinic.local", patientEmail, "Randevunuz alındı", $"{start} - {price} TL");
            File.AppendAllText("log.txt", $"{DateTime.Now}: Randevu {appointment.Id} oluşturuldu\n");

            return "OK";
        }

        public string Cancel(int appointmentId)
        {
            var a = Appointments.FirstOrDefault(x => x.Id == appointmentId);
            if (a == null) return "Bulunamadı";
            if (a.Status == "Completed") return "Tamamlanmış randevu iptal edilemez";

            if ((a.Start - DateTime.Now).TotalHours < 24)
                a.CancellationFee = a.Price * 0.5m;

            a.Status = "Cancelled";
            // new SmtpClient("smtp.clinic.local").Send("noreply@clinic.local", a.PatientEmail,
            //     "Randevunuz iptal edildi", $"İptal ücreti: {a.CancellationFee} TL");
            return "OK";
        }
    }

    public class Appointment
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public string PatientEmail { get; set; } = "";
        public DateTime Start { get; set; }
        public string Type { get; set; } = "";
        public decimal Price { get; set; }
        public decimal CancellationFee { get; set; }
        public string Status { get; set; } = "";
    }
}
