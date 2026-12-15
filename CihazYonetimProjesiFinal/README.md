# Akıllı Ev Simülatörü – Final

## Projenin amacı

Evdeki lamba, klima ve güvenlik sistemini konsoldan yönetmeyi sağlayan bir simülatördür. Dört hafta boyunca adım adım geliştirilmiştir.

## Temel özellikler

- Cihaz listeleme, ekleme, açma ve kapatma
- Lamba parlaklığını (1-100) ve klima sıcaklığını (16-30 °C) ayarlama
- Cihaz kapatılıp açıldığında son ayarın korunması
- Başarılı işlemlerden sonra bildirim gönderme
- Hazır senaryolar:
  - **Evden Çıkış:** Lambalar ve klimalar kapanır, güvenlik sistemi açılır.
  - **Gece:** Lambalar kapanır, klimalar 20 dereceye ayarlanır, güvenlik sistemi açılır.
- İşlemleri `islem_gecmisi.txt` dosyasına kaydetme ve geçmişi görüntüleme

## Kullanılan OOP kavramları

- **Soyutlama:** `Cihaz` soyut bir sınıftır, ortak özellikleri tutar.
- **Kalıtım:** `Lamba`, `Klima` ve `GuvenlikSistemi`, `Cihaz` sınıfından türer.
- **Çok biçimlilik:** Her cihaz `BilgileriGoster()` metodunu kendine göre uygular. Senaryolar da `ISenaryo` üzerinden çalıştırılır.
- **Kapsülleme:** `AcikMi`, parlaklık ve sıcaklık dışarıdan doğrudan değiştirilemez, yalnızca metotlarla değişir.
- **Interface:** `IAyarlanabilir`, `IBildirimServisi`, `IIslemKaydi`, `ISenaryo`

## Kullanılan SOLID prensipleri

- **Tek Sorumluluk (S):** Bildirim gönderme `KonsolBildirimServisi`, dosya işlemleri `DosyaKayitServisi`, cihaz yönetimi `CihazYoneticisi` sınıfındadır.
- **Açık/Kapalı (O):** Yeni bir senaryo, `ISenaryo`'yu uygulayan yeni bir sınıf yazılıp listeye eklenerek oluşturulur. `CihazYoneticisi` değişmez.
- **Liskov Yerine Geçme (L):** Bütün cihazlar `Cihaz` türüyle aynı listede sorunsuz kullanılır.
- **Arayüz Ayrımı (I):** `GuvenlikSistemi` ayarlanamadığı için `IAyarlanabilir`'i uygulamaz.
- **Bağımlılığın Tersine Çevrilmesi (D):** `CihazYoneticisi` somut sınıflara değil, `IBildirimServisi` ve `IIslemKaydi` interface'lerine bağlıdır. Bunlar constructor ile verilir.

## Programın çalıştırılması

.NET 11 SDK gereklidir. Repository klasöründe:

```
dotnet run --project CihazYonetimProjesiFinal
```

Rider veya Visual Studio'da `nyp-lab.sln` açılıp `CihazYonetimProjesiFinal` projesi de çalıştırılabilir.

İşlem geçmişi, programın çalıştığı klasördeki `islem_gecmisi.txt` dosyasında tutulur.
