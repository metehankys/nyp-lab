# Hafta 3 – Bildirim Sistemi

Akıllı Ev Simülatörü'ne bildirim sistemi eklendi. Başarılı bir cihaz ekleme, açma, kapatma veya ayarlama işleminden sonra kullanıcıya bildirim gönderiliyor:

```
Salon Lambasi acildi.
Salon Klimasi 22 degerine ayarlandi.
Guvenlik Sistemi kapatildi.
```

Başarısız işlemlerde (cihaz bulunamadı, cihaz zaten açık, geçersiz değer, ayarlanamayan cihaz) bildirim gönderilmiyor. Bunun yerine kullanıcıya hata mesajı gösteriliyor ve program çalışmaya devam ediyor.

## Yapı

```
Program                  → yalnızca menü
CihazYoneticisi          → cihaz listesi ve cihaz işlemleri
   └── IBildirimServisi  → bildirim gönderme
          └── KonsolBildirimServisi

Cihaz (abstract)
 ├── Lamba            : IAyarlanabilir
 ├── Klima            : IAyarlanabilir
 └── GuvenlikSistemi
```

## Sorular

### CihazYoneticisi neden oluşturuldu?

Hafta 2'de `Program` sınıfı hem menüyü yönetiyor hem de cihaz listesini tutup cihaz ekleme, bulma, açma, kapatma ve ayarlama işlerini yapıyordu. Tek bir sınıf birçok işten sorumluydu.

`CihazYoneticisi` ile bu sorumluluklar ayrıldı. `Program` artık yalnızca menüyü gösteriyor ve kullanıcının seçimini yöneticiye iletiyor. Cihazlarla ilgili bütün işlemler `CihazYoneticisi` içinde. Böylece kod daha düzenli, okunması ve değiştirilmesi daha kolay oldu.

### CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?

`CihazYoneticisi` somut `KonsolBildirimServisi` sınıfını tanımaz. Yalnızca `IBildirimServisi` interface'ini bilir ve `BildirimGonder()` metodunu çağırır. Bildirimin konsola mı, SMS'e mi, e-postaya mı gittiğini bilmesine gerek yoktur.

İleride örneğin bir `SmsBildirimServisi` yazılırsa, bu sınıfın `IBildirimServisi`'ni uygulaması yeterli olur. `CihazYoneticisi` sınıfında hiçbir değişiklik yapmak gerekmez.

### Bildirim servisi neden constructor üzerinden verilmektedir?

`CihazYoneticisi` bildirim servisini kendi içinde `new KonsolBildirimServisi()` ile oluştursaydı, yine konsol servisine bağlı kalırdı ve servisi değiştirmek için sınıfın kodunu değiştirmek gerekirdi.

Servis constructor üzerinden dışarıdan verildiğinde (dependency injection) hangi servisin kullanılacağına `Program` karar verir:

```csharp
IBildirimServisi servis1 = new KonsolBildirimServisi();
CihazYoneticisi yonetici = new CihazYoneticisi(cihazlar, servis1);
```

Bildirim yöntemini değiştirmek için yalnızca bu satır değişir. Ayrıca test sırasında yöneticiye sahte (test amaçlı) bir bildirim servisi vermek de mümkün olur.

### Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları

| Prensip | Projede nerede? | Amacı |
|---|---|---|
| **S** – Single Responsibility (Tek Sorumluluk) | `Program` yalnızca menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirim göndermeyi yönetir. `Lamba`, `Klima` ve `GuvenlikSistemi` yalnızca kendi durumlarını yönetir; ekrana mesaj yazmaz, bildirim göndermez. | Her sınıfın değişmek için tek bir sebebi olsun. Bildirim yöntemi değişince cihaz sınıflarına dokunmak gerekmesin. |
| **O** – Open/Closed (Açık/Kapalı) | Yeni bir bildirim yöntemi, `IBildirimServisi`'ni uygulayan yeni bir sınıf yazılarak eklenir. Yeni bir ayarlanabilir cihaz da `IAyarlanabilir`'i uygulayarak eklenir. | Sistem yeni özelliklere açık, mevcut kodun değiştirilmesine kapalı olsun. |
| **L** – Liskov Substitution (Yerine Geçme) | `Lamba`, `Klima` ve `GuvenlikSistemi` her yerde `Cihaz` olarak kullanılabilir. `List<Cihaz>` içinde birlikte tutulur ve `BilgileriGoster()` her biri için doğru çalışır. | Alt sınıflar, üst sınıfın beklendiği her yerde sorunsuz kullanılabilsin. |
| **I** – Interface Segregation (Arayüz Ayrımı) | Ayarlama özelliği `Cihaz` sınıfına değil, ayrı `IAyarlanabilir` interface'ine konuldu. `GuvenlikSistemi` bu interface'i uygulamaz. | Sınıflar kullanmadıkları metotları uygulamaya zorlanmasın. |
| **D** – Dependency Inversion (Bağımlılığın Tersine Çevrilmesi) | `CihazYoneticisi` somut `KonsolBildirimServisi`'ne değil, soyut `IBildirimServisi`'ne bağlıdır. Servis constructor üzerinden verilir. | Üst seviye sınıflar alt seviye detaylara değil, soyutlamalara bağlı olsun. |
