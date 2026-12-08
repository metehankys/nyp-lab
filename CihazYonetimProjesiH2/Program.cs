interface IAyarlanabilir
{
    string AyarAciklamasi { get; }
    bool Ayarla(int deger);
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

    public virtual void Ac()
    {
        if (AcikMi)
        {
            Console.WriteLine($"{Ad} zaten acik");
            return;
        }
        AcikMi = true;
        Console.WriteLine($"{Ad} acildi");
    }

    public virtual void Kapat()
    {
        if (!AcikMi)
        {
            Console.WriteLine($"{Ad} zaten kapali");
            return;
        }
        AcikMi = false; // Saklanan parlaklık / sıcaklık değerlerine dokunulmaz
        Console.WriteLine($"{Ad} kapatildi");   
    }

    public abstract void BilgileriGoster();
}

class Klima : Cihaz, IAyarlanabilir
{
    // Kapanmadan önceki sıcaklık burada saklanır, kapatınca kaybolmaz
    private int kayitliSicaklik { get; set; } = 24;

    // Kapalıyken 0, açıkken saklanan değer
    public int HedefSicaklik => AcikMi ? kayitliSicaklik : 0;   

    public Klima(int kimlik, string ad) : base(kimlik, ad) { }

    public string AyarAciklamasi => "Hedef sicaklik (16-30 Celcius)";

    public bool Ayarla(int deger)
    {
        if (deger < 16 || deger > 30)
        {
            Console.WriteLine("Sicaklik 16-30 Celcius arasinda olmalidir.");
            return false;
        }
        kayitliSicaklik = deger;
        Console.WriteLine($"{Ad} hedef sicakligi {HedefSicaklik} Celcius yapildi.");
        return true;
    }

    public override void BilgileriGoster()
    {
        Console.WriteLine($"[{Kimlik}] {Ad} - Klima - {DurumYazisi} - Hedef Sicaklik: {HedefSicaklik} °C");
    }
}
class Lamba : Cihaz, IAyarlanabilir
{
    // Kapanmadan önceki parlaklık burada saklanır, kapatınca kaybolmaz
    private int kayitliParlaklik = 50;

    // Kapalıyken 0, açıkken saklanan değer
    public int Parlaklik => AcikMi ? kayitliParlaklik : 0;

    public Lamba(int kimlik, string ad) : base(kimlik, ad) { }

    public string AyarAciklamasi => "Parlaklik (1-100)";

    public bool Ayarla(int deger)
    {
        if (deger < 1 || deger > 100)
        {
            Console.WriteLine("Hata: Parlaklik 1-100 arasinda olmalidir. Deger degistirilmedi.");
            return false;
        }
        kayitliParlaklik = deger;
        Console.WriteLine($"{Ad} parlakligi %{Parlaklik} yapildi.");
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
        List<Cihaz> cihazlar = new List<Cihaz>
        {
            new Lamba(1, "Salon Lambasi"),
            new Klima(2, "Salon Klimasi"),
            new GuvenlikSistemi(3, "Guvenlik Sistemi")
        };
        while (true)
        {
            Console.WriteLine("\n--- AKILLI EV ---");
            Console.WriteLine("1- Cihazlari listele");
            Console.WriteLine("2- Yeni cihaz ekle");
            Console.WriteLine("3- Cihaz ac");
            Console.WriteLine("4- Cihaz kapat");
            Console.WriteLine("5- Cihaz Ayarla");
            Console.WriteLine("0- Cikis");
            Console.Write("Seciminiz: ");
            
            string secim = Console.ReadLine() ?? "";
            
            switch (secim)
            {
                case "1": CihazlariListele(cihazlar); break;
                case "2": CihazEkle(cihazlar); break;
                case "3": CihazAcKapat(cihazlar, true); break;
                case "4": CihazAcKapat(cihazlar, false); break;
                case "5": CihazAyarla(cihazlar); break;
                case "0": return;
                default: Console.WriteLine("Gecersiz secim."); break;
            }
        }
        
    }
    static void CihazlariListele(List<Cihaz> cihazlar)
    {
        if (cihazlar.Count == 0)
        {
            Console.WriteLine("Kayitli cihaz yok.");
            return;
        }
        foreach (Cihaz c in cihazlar)
            c.BilgileriGoster();
    }
    static void CihazEkle(List<Cihaz> cihazlar)
    {
        int kimlik = SayiOku("Kimlik: ");

        if (CihazBul(cihazlar, kimlik) != null)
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
        Console.WriteLine("Cihaz eklendi.");
    }

    static void CihazAcKapat(List<Cihaz> cihazlar, bool ac)
    {
        int kimlik = SayiOku("Cihaz kimligi: ");
        Cihaz? cihaz = CihazBul(cihazlar, kimlik);
        if (cihaz == null)
        {
            Console.WriteLine("Hata: Bu kimlige sahip cihaz bulunamadi.");
            return;
        }

        if (ac) cihaz.Ac();
        else cihaz.Kapat();
    }
    static void CihazAyarla(List<Cihaz> cihazlar)
    {
        int kimlik = SayiOku("Cihaz kimligi: ");
        Cihaz? cihaz = CihazBul(cihazlar, kimlik);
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
        ayarlanabilir.Ayarla(deger);
    }
    static Cihaz? CihazBul(List<Cihaz> cihazlar, int kimlik)
    {
        foreach (Cihaz c in cihazlar)
        {
            if (c.Kimlik == kimlik)
                return c;
        }
        return null;
    }
    static int SayiOku(string mesaj)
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
