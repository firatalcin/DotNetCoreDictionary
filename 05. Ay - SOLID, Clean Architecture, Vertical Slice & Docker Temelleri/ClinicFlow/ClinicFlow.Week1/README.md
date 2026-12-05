# ClinicFlow — Hafta 1: God Class'tan SOLID'e

## Koku raporu (başlangıç kodu: `AppointmentManager.cs`)

### 1. SOLID ihlalleri

| #   | Koku                                                                                               | Nerede                            | İlke         | Neden sorun?                                                                                                                              | Düzeldiği adım |
| --- | -------------------------------------------------------------------------------------------------- | --------------------------------- | ------------ | ----------------------------------------------------------------------------------------------------------------------------------------- | -------------- |
| K1  | **God class:** tek sınıf doğrulama, fiyat, kayıt, bildirim, log ve iptal işlerinin hepsini yapıyor | `AppointmentManager`              | **SRP**      | Değişmek için 6 ayrı sebebi var. Fiyat değişince bildirim kodunun bulunduğu dosyaya da dokunuluyor                                        | 5, 6, 7, 8, 9  |
| K2  | **`switch (type)`** ile fiyat belirleme, fiyatlar kodun içine gömülü                               | `Book()`                          | **OCP**      | Yeni muayene türü eklemek için mevcut metodu açıp değiştirmek gerekiyor                                                                   | 8, 12          |
| K3  | **İptal politikası gömülü:** 24 saat / %50 kuralı `Cancel()` içinde sabit                          | `Cancel()`                        | **OCP**, SRP | Politika değişirse (ör. VIP hastaya ücretsiz iptal) iptal akışının kendisi değişmek zorunda                                               | 9              |
| K4  | **`new SmtpClient(...)`** doğrudan oluşturuluyor, iki kez tekrarlanmış                             | `Book()`, `Cancel()`              | **DIP**      | Üst seviye iş kuralı alt seviye bir altyapıya (SMTP) bağlı. Sunucu yoksa çöküyor, test edilemiyor                                         | 7              |
| K5  | **`File.AppendAllText("log.txt")`**                                                                | `Book()`                          | **DIP**      | Diske yazıyor, dosyanın yeri programın çalıştırıldığı klasöre göre değişiyor. Test çalışınca diske dosya bırakıyor                        | 7              |
| K6  | **`DateTime.Now`** üç yerde kullanılıyor (gizli bağımlılık)                                        | `Book()`, `Cancel()`              | **DIP**      | Sonuç gerçek saate bağlı. "24 saatten az kala iptal" testi günün saatine göre bazen geçiyor, bazen kalıyor                                | 7              |
| K7  | **`public static List<Appointment>`** global ve değiştirilebilir durum                             | `AppointmentManager.Appointments` | **SRP**, DIP | Kayıt sorumluluğu iş sınıfının içinde. Herkes listeyi doğrudan değiştirebiliyor. Testler aynı listeyi paylaştığı için birbirini etkiliyor | 6              |

**ISP ve LSP hakkında:** Başlangıç kodunda hiç interface ya da kalıtım yok. Bu yüzden bu iki ilke doğrudan **ihlal edilmiyor**, çünkü bölünecek bir interface ya da yerine geçecek bir alt sınıf yok. ISP, interface'leri oluşturduktan sonra 13. adımda değerlendirilecek.

### 2. SOLID dışı kokular

| #   | Koku                                                                      | Nerede               | Neden sorun?                                                                               | Düzeldiği adım            |
| --- | ------------------------------------------------------------------------- | -------------------- | ------------------------------------------------------------------------------------------ | ------------------------- |
| K8  | **Primitive obsession:** durumlar string (`"Scheduled"`, `"Cancelled"`)   | `Appointment.Status` | `"Canceled"` gibi bir yazım hatası derlenir ama çalışma anında sessizce yanlış sonuç verir | 4                         |
| K9  | **Hata kodu olarak string:** metotlar `"OK"` ya da hata mesajı döndürüyor | `Book()`, `Cancel()` | Çağıran taraf mesaj metnini karşılaştırmak zorunda. Mesaj değişince testler kırılır        | 3. hafta (Result pattern) |
| K10 | **Kırılgan Id üretimi:** `Id = Appointments.Count + 1`                    | `Book()`             | Listeden kayıt silinirse ya da iki istek aynı anda gelirse aynı Id iki kez üretilir        | 6                         |
| K11 | **Anemik model:** `Appointment` sınıfının tüm property'leri `public set`  | `Appointment`        | Herkes `Status = "Completed"` yazarak kuralları atlayabilir                                | 2. hafta (rich domain)    |
| K12 | **Sihirli sayılar:** `9`, `17`, `30`, `24`, `0.5m`, `1500`...             | Her yerde            | Sayının ne anlama geldiği adından anlaşılmıyor                                             | 5, 8, 9                   |
| K13 | **Zayıf e-posta kontrolü:** yalnızca `Contains("@")`                      | `Book()`             | `"@"` tek başına geçerli sayılıyor. Bu hafta kapsam dışı, not olarak duruyor               | —                         |

### 3. Hatalar (bug): kod bugün yanlış sonuç üretiyor

| #   | Hata                                                                                                               | İhlal edilen iş kuralı                       | Nasıl gördüm                             | Düzeldiği adım |
| --- | ------------------------------------------------------------------------------------------------------------------ | -------------------------------------------- | ---------------------------------------- | -------------- |
| H1  | **Hafta sonu kontrolü yok:** cumartesi ve pazar günlerine randevu veriliyor                                        | Kural 1: mesai hafta içi                     | Console senaryosu 5: cumartesi → `OK`    | 11             |
| H2  | **İptal yalnızca `Completed` durumuna bakıyor:** iptal edilmiş ya da NoShow olan randevu tekrar iptal edilebiliyor | Kural 6: yalnızca Scheduled değiştirilebilir | Console senaryosu 7: ikinci iptal → `OK` | 9              |
| H3  | **Slot kontrolü saniyeye bakmıyor:** `10:00:15` geçerli bir slot sayılıyor                                         | Kural 1: 30 dakikalık slotlar                | Kod okuyarak                             | 11             |
