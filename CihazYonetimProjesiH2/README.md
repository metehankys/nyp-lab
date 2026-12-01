# NYP Lab – Akıllı Ev Cihaz Yönetimi

| Klasör | Açıklama |
|---|---|
| `CihazYonetimProjesiH1` | Hafta 1: Tek bir `Cihaz` sınıfı ile cihaz listeleme, ekleme, açma ve kapatma |
| `CihazYonetimProjesiH2` | Hafta 2: Soyut `Cihaz` sınıfı, `Lamba` / `Klima` / `GuvenlikSistemi` alt sınıfları ve `IAyarlanabilir` arayüzü |

## Hafta 2

### Hafta 1'deki Cihaz sınıfı Hafta 2'de nasıl değişti?

- `Cihaz` sınıfı **soyut (abstract)** hale getirildi; artık doğrudan `new Cihaz(...)` ile nesne oluşturulamıyor.
- Bütün cihazların ortak özellikleri olan `Kimlik`, `Ad` ve `AcikMi` ile ortak davranışlar olan `Ac()` ve `Kapat()` bu sınıfta kaldı.
- `BilgileriGoster()` metodu **abstract** yapıldı; her cihaz kendi bilgisini kendisi gösteriyor.
- **Refactoring:** Hafta 1'deki `CihazTuru` enum'u ve `Tur` özelliği kaldırıldı. Cihazın türü artık nesnenin sınıfından (`Lamba`, `Klima`, `GuvenlikSistemi`) belli olduğu için bu bilgi gereksiz hale geldi.

### Neden Lamba, Klima ve GuvenlikSistemi ayrı sınıflara ayrıldı?

Her cihazın kendine özel bilgisi ve kuralı var:

- Lambanın **parlaklığı** vardır (başlangıç %50, yalnızca 1–100).
- Klimanın **hedef sıcaklığı** vardır (başlangıç 24 °C, yalnızca 16–30).
- Güvenlik sisteminin ayarlanabilir bir değeri yoktur.

Bunları tek bir sınıfta tutmak, her cihazda kullanılmayan alanlar ve `if (tur == ...)` kontrolleri demek olurdu. Ayrı sınıflar sayesinde her cihaz yalnızca kendi verisini taşıyor, kendi kurallarını uyguluyor ve listeleme sırasında kendi bilgisini gösteriyor (polimorfizm). Yeni bir cihaz türü eklemek de mevcut sınıfları değiştirmeden yeni bir alt sınıf yazmakla mümkün.

### IAyarlanabilir neden yalnızca lamba ve klimada kullanıldı?

`IAyarlanabilir`, "bu cihazın ayarlanabilir bir değeri var" anlamına gelir. Lambanın parlaklığı ve klimanın hedef sıcaklığı ayarlanabilir, güvenlik sisteminin ise yalnızca açık/kapalı durumu vardır. Bu yüzden güvenlik sistemi bu arayüzü uygulamaz.

Menüdeki "Cihaz Ayarla" işlemi cihazın türüne değil, `IAyarlanabilir` olup olmadığına bakar. Güvenlik sistemi seçildiğinde kullanıcıya cihazın ayarlanabilir olmadığı bildirilir. İleride ayarlanabilir yeni bir cihaz eklenirse yalnızca bu arayüzü uygulaması yeterli olur.
