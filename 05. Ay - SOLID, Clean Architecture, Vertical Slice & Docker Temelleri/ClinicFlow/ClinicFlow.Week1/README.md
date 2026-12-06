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
## ISP kararı: `IAppointmentStore` neden bölünmedi?

| Tüketici | Add | GetById | IsSlotTaken | GetAll |
|---|---|---|---|---|
| AppointmentService | ✔ | ✔ | ✔ | — |
| Program.cs (demo) | — | — | — | ✔ |
| Testler | — | ✔ | — | ✔ |

- Tek üretim tüketicisi (`AppointmentService`) aynı akış içinde **hem okuyor hem yazıyor**: önce "slot dolu mu?" diye soruyor, sonra ekliyor. Reader/Writer diye bölseydik servis iki interface'e birden bağımlı olurdu. Kazanç sıfır, karmaşıklık artı.
- Servisin kullanmadığı tek metot `GetAll`. Bu küçük bir uyumsuzluk, ama bedeli yok: depo için ayrı bir fake yazmıyoruz, testler gerçek `InMemoryAppointmentStore` kullanıyor.
- **Ne zaman bölünecek?** Yalnızca okuma yapan ayrı bir tüketici ortaya çıktığında. 3. haftada CQRS ile sorgu tarafı ayrıldığında bu durum oluşacak.

## Self review: "Bu sınıf olmasaydı ne kötü olurdu?"

| Sınıf | Olmasaydı ne olurdu? | Cevap gücü | Karar |
|---|---|---|---|
| `AppointmentStatus` | Durumlar string kalırdı; `"Canceled"` yazım hatası derlenir ve çakışma kontrolü sessizce bozulurdu | Güçlü | Kalıyor |
| `AppointmentRules` | Mesai/slot/hafta sonu kuralları `Book()` içinde akışla karışık dururdu; hafta sonu kuralını eklerken randevu oluşturma kodunu açmak gerekirdi | Güçlü | Kalıyor |
| `IAppointmentStore` | Servis somut listeye bağlı kalırdı; 2. haftada SQL Server'a geçerken servisi yeniden yazmak gerekirdi | Güçlü | Kalıyor |
| `InMemoryAppointmentStore` | Kayıt için `static List` dönerdi; testler birbirinin verisini görürdü, `Count + 1` Id hatası geri gelirdi | Güçlü | Kalıyor |
| `INotificationSender` | Servis SMTP'ye yapışık kalırdı; testler mail sunucusu olmadan çalışmazdı (`FakeNotificationSender` var olamazdı) | Güçlü | Kalıyor |
| `ConsoleNotificationSender` | Uygulamada bildirim gönderecek kimse olmazdı | Güçlü (zorunlu implementasyon) | Kalıyor |
| `IPricingStrategy` + 4 strateji | Yeni tür için `switch` açılırdı. **Ama:** fiyatlar bugün sabit sayı; bir `Dictionary<string, decimal>` de OCP'yi sağlardı | Orta | Kalıyor: görev istiyor, ve fiyat hesap gerektirdiği an (mesafe ücreti, indirim) asıl değerini gösterecek |
| `ICancellationPolicy` | Tek implementasyonu var, iş kurallarında ikinci politika yok | **Zayıf** | Kalıyor, çünkü görev açıkça istiyor. Gerçek projede ikinci politika gelene kadar interface yazılmazdı (YAGNI) |
| `StandardCancellationPolicy` | 24 saat / %50 kuralı `Cancel()` içinde sihirli sayılarla dururdu | Orta | Kalıyor |
| `AppointmentService` | Eski `AppointmentManager`; akışı yöneten tek yer | Zorunlu | Kalıyor |

**Sonuç:** Geri birleştirilen sınıf yok. En zayıf aday `ICancellationPolicy`: tek implementasyonlu bir interface, YAGNI'ye karşı bilinçli bir istisna.

## Koku raporunun son durumu

| Kod | Durum |
|---|---|
| K1 God class | ✔ Kapandı (Adım 5–9) |
| K2 `switch (type)` | ✔ Kapandı (Adım 8, kanıt: Adım 12) |
| K3 Gömülü iptal politikası | ✔ Kapandı (Adım 9) |
| K4 `SmtpClient` | ✔ Kapandı (Adım 7) |
| K5 `File.AppendAllText` | ✔ Kapandı (Adım 7) |
| K6 `DateTime.Now` | ✔ Kapandı (Adım 7) |
| K7 `static List` | ✔ Kapandı (Adım 6) |
| K8 String durumlar | ✔ Kapandı (Adım 4) |
| K9 String hata dönüşü | ⏳ 3. hafta (Result pattern) |
| K10 `Count + 1` Id | ✔ Kapandı (Adım 6) |
| K11 Anemik model | ⏳ 2. hafta (rich domain) |
| K12 Sihirli sayılar | ✔ Kapandı (Adım 5, 8, 9) |
| K13 Zayıf e-posta kontrolü | ➖ Kapsam dışı |
| H1 Hafta sonu | ✔ Düzeldi (Adım 11) |
| H2 Tekrar iptal | ✔ Düzeldi (Adım 9) |
| H3 Saniyeli slot | ✔ Düzeldi (Adım 11) |