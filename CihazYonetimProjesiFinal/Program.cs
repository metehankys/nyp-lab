//islem gecmisi gostermeyi try catch ile yap

interface IAyarlanabilir
{
    string AyarAciklamasi { get; }
    bool Ayarla(int deger);
}

interface IBildirimServisi
{
    void BildirimGonder(string mesaj);
}

class KonsolBildirimServisi : IBildirimServisi
{
    public void BildirimGonder(string mesaj)
    {
        Console.WriteLine(mesaj);
    }
    
}

interface IIslemKaydi
{
    void Kaydet(string mesaj);
    void GecmisiGoster();
}

class DosyaKayitServisi : IIslemKaydi
{
    private const string DosyaYolu = "islem_gecmisi.txt";

    public void Kaydet(string mesaj)
    {
        try
        {
            File.AppendAllText(DosyaYolu, $"{DateTime.Now:dd.MM.yyyy HH:mm:ss} - {mesaj}{Environment.NewLine}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Hata: Islem dosyaya kaydedilemedi. {ex.Message}");
        }
    }

    public void GecmisiGoster()
    {
        try
        {
            Console.WriteLine(File.ReadAllText(DosyaYolu));
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Henuz kayit bulunmuyor.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Hata: Islem gecmisi okunamadi. {ex.Message}");
        }
    }
}

interface ISenaryo
{
    string Ad { get; }
    void Calistir(CihazYoneticisi yonetici);
}

class EvdenCikisSenaryosu : ISenaryo
{
    public string Ad => "Evden Cikis";

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz c in yonetici.Cihazlar)
        {
            if (c is Lamba || c is Klima)
            {
                yonetici.Kapat(c);
            }
            else if (c is GuvenlikSistemi)
            {
                yonetici.Ac(c);
            }
        }
    }
}

class GeceSenaryosu : ISenaryo
{
    public string Ad => "Gece";

    public void Calistir(CihazYoneticisi yonetici)
    {
        foreach (Cihaz c in yonetici.Cihazlar)
        {
            if (c is Lamba)
            {
                yonetici.Kapat(c);
            }

            else if (c is Klima)
            {
                yonetici.Ac(c);
                yonetici.Ayarla(c, 20);
            }
            else if (c is GuvenlikSistemi)
            {
                yonetici.Ac(c);
            }
        }
    }
}
class CihazYoneticisi
{
    IBildirimServisi bildirimServisi{get; set;}
    private IIslemKaydi islemKaydi;
    public IReadOnlyList<Cihaz> Cihazlar => cihazlar;
    private List<Cihaz> cihazlar = new List<Cihaz>();
    
    public CihazYoneticisi(List<Cihaz> clistesi, IBildirimServisi bildirimServisi,IIslemKaydi islemKaydi)
    {
        this.bildirimServisi = bildirimServisi;
        this.islemKaydi = islemKaydi;
        foreach (Cihaz c in clistesi)
        {
            cihazlar.Add(c);
        }
    }

    private void Bildir(string mesaj)
    {
        bildirimServisi.BildirimGonder(mesaj);
        islemKaydi.Kaydet(mesaj);
    }

    public bool Ac(Cihaz c)
    {
        if (!c.Ac())
        {
            return false;
        }
        Bildir($"{c.Ad} acildi.");
        return true;
    }

    public bool Kapat(Cihaz c)
    {
        if (!c.Kapat())
        {
            return false;
        }

        Bildir($"{c.Ad} kapatildi.");
        return true;
    }
    public bool Ayarla(Cihaz cihaz, int deger)
    {
        if (cihaz is not IAyarlanabilir ayarlanabilir || !cihaz.AcikMi || !ayarlanabilir.Ayarla(deger))
            return false;
        Bildir($"{cihaz.Ad} {deger} degerine ayarlandi.");
        return true;
    }

    public void SenaryoCalistir(List<ISenaryo> senaryolar)
    {
        Console.WriteLine("Mevcut Senaryolar:");
        for(int i =0;i<senaryolar.Count;i++)
        {
            Console.WriteLine($"{i + 1}- {senaryolar[i].Ad}");
        }

        int secim = SayiOku("Senaryo Numarasi: ");
        if (secim < 1 || secim > senaryolar.Count)
        {
            Console.WriteLine("Hata: Gecersiz senaryo secimi.");
            return;
        }
        ISenaryo senaryo = senaryolar[secim - 1];
        senaryo.Calistir(this);
        Bildir($"{senaryo.Ad} senaryosu calistirildi.");
    }
    
    public void CihazlariListele()
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Kayitli cihaz yok.");
            return;
        }
        foreach (Cihaz c in cihazlar)
            c.BilgileriGoster();
    }
    public void CihazEkle()
    {
        int kimlik = SayiOku("Kimlik: ");

        if (CihazBul(kimlik) != null)
        {
            Console.WriteLine("Hata: Bu kimlige sahip bir cihaz zaten var.");
            return;
        }

        Console.Write("Ad: ");
        string ad = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(ad))
        {
            Console.WriteLine("Hata: Ad bos olamaz.");
            return;
        }

        Console.WriteLine("Tur: 1- Lamba, 2- Klima, 3- Guvenlik Sistemi");
        int turNo = SayiOku("Tur numarasi: ");

        Cihaz yeniCihaz;
        switch (turNo)
        {
            case 1: yeniCihaz = new Lamba(kimlik, ad); break;
            case 2: yeniCihaz = new Klima(kimlik, ad); break;
            case 3: yeniCihaz = new GuvenlikSistemi(kimlik, ad); break;
            default:
                Console.WriteLine("Hata: Gecersiz cihaz turu.");
                return;
        }

        cihazlar.Add(yeniCihaz);
        Bildir($"{yeniCihaz.Ad} eklendi.");
    }

    public void CihazAcKapat(bool ac)
    {
        int kimlik = SayiOku("Cihaz kimligi: ");
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Bu kimlige sahip cihaz bulunamadi.");
            return;
        }

        if (ac)
        {
            if (!Ac(cihaz))
                Console.WriteLine($"{cihaz.Ad} zaten acik.");
        }
        else
        {
            if (!Kapat(cihaz))
                Console.WriteLine($"{cihaz.Ad} zaten kapali.");
        }
    }
    public void CihazAyarla()
    {
        int kimlik = SayiOku("Cihaz kimligi: ");
        Cihaz? cihaz = CihazBul(kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Bu kimlige sahip cihaz bulunamadi.");
            return;
        }

        if (cihaz is not IAyarlanabilir ayarlanabilir)
        {
            Console.WriteLine($"{cihaz.Ad} ayarlanabilir bir cihaz degil.");
            return;
        }

        if (!cihaz.AcikMi)
        {
            Console.WriteLine($"Hata: {cihaz.Ad} kapali. Kapali cihaz ayarlanamaz.");
            return;
        }

        int deger = SayiOku($"{ayarlanabilir.AyarAciklamasi}: ");
        if (!Ayarla(cihaz, deger))
            Console.WriteLine($"Hata: Gecersiz deger. {ayarlanabilir.AyarAciklamasi}. Mevcut deger degistirilmedi.");
    }
    public Cihaz? CihazBul(int kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }
    public int SayiOku(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            if (int.TryParse(Console.ReadLine(), out int sayi))
                return sayi;
            Console.WriteLine("Lutfen gecerli bir sayi girin.");
        }
    }
}
abstract class Cihaz
{
    public int Kimlik { get; }
    public string Ad { get; }
    public bool AcikMi { get; private set; }
    protected string DurumYazisi => AcikMi ? "Acik" : "Kapali";
    public Cihaz(int kimlik, string ad)
    {
        this.Kimlik = kimlik;
        this.Ad = ad;
        AcikMi = false;
    }

    public virtual bool Ac()
    {
        if (AcikMi)
        {
            return false;
        }
        AcikMi = true;
        return true;
    }

    public virtual bool Kapat()
    {
        if (!AcikMi)
        {
            return false;
        }
        AcikMi = false;
        return true;
    }

    public abstract void BilgileriGoster();
}

class Klima : Cihaz, IAyarlanabilir
{
    private int kayitliSicaklik { get; set; } = 24;
    
    public int HedefSicaklik => AcikMi ? kayitliSicaklik : 0;   

    public Klima(int kimlik, string ad) : base(kimlik, ad) { }

    public string AyarAciklamasi => "Hedef sicaklik (16-30 Celcius)";

    public bool Ayarla(int deger)
    {
        if (deger < 16 || deger > 30)
        {
            return false;
        }
        kayitliSicaklik = deger;
        return true;
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"[{Kimlik}] {Ad} - Klima - {DurumYazisi} - Hedef Sicaklik: {HedefSicaklik} °C");
    }
}
class Lamba : Cihaz, IAyarlanabilir
{
    private int kayitliParlaklik { get; set; } = 50;
    
    public int Parlaklik => AcikMi ? kayitliParlaklik : 0;

    public Lamba(int kimlik, string ad) : base(kimlik, ad) { }

    public string AyarAciklamasi => "Parlaklik (1-100)";

    public bool Ayarla(int deger)
    {
        if (deger < 1 || deger > 100)
        {
            return false;
        }
        kayitliParlaklik = deger;
        return true;
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"[{Kimlik}] {Ad} - Lamba - {DurumYazisi} - Parlaklik: %{Parlaklik}");
    }
}

class GuvenlikSistemi : Cihaz
{
    public GuvenlikSistemi(int kimlik, string ad) : base(kimlik, ad){}

    public override void BilgileriGoster()
    {
        Console.WriteLine($"[{Kimlik}] {Ad} - Guvenlik Sistemi - Durum: {DurumYazisi}");
    }
}
class Program
{
    static void Main(string[] args)
    {
        IBildirimServisi servis1 = new KonsolBildirimServisi();
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Lamba(1, "Salon Lambasi"),
            new Klima(2, "Salon Klimasi"),
            new GuvenlikSistemi(3, "Guvenlik Sistemi")
        };
        IIslemKaydi islemKaydi = new DosyaKayitServisi();
        List<ISenaryo> senaryolar = new List<ISenaryo>
        {
            new EvdenCikisSenaryosu(),
            new GeceSenaryosu()
        };
        CihazYoneticisi yonetici = new CihazYoneticisi(cihazlar, servis1, islemKaydi);
        while (true)
        {
            Console.WriteLine("\n--- AKILLI EV ---");
            Console.WriteLine("1- Cihazlari listele");
            Console.WriteLine("2- Yeni cihaz ekle");
            Console.WriteLine("3- Cihaz ac");
            Console.WriteLine("4- Cihaz kapat");
            Console.WriteLine("5- Cihaz Ayarla");
            Console.WriteLine("6- Senaryo Calistir");
            Console.WriteLine("7- Islem Gecmisini Goster");
            Console.WriteLine("0- Cikis");
            Console.Write("Seciminiz: ");
            
            string secim = Console.ReadLine() ?? "";
            
            switch (secim)
            {
                case "1": yonetici.CihazlariListele(); break;
                case "2": yonetici.CihazEkle(); break;
                case "3": yonetici.CihazAcKapat(true); break;
                case "4": yonetici.CihazAcKapat(false); break;
                case "5": yonetici.CihazAyarla(); break;
                case "6": yonetici.SenaryoCalistir(senaryolar); break;
                case "7": islemKaydi.GecmisiGoster(); break;
                case "0": return;
                default: Console.WriteLine("Gecersiz secim."); break;
            }
        }
        
    }
}
