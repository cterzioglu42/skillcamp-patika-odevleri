using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Hesap
{
    public string Kullanici;
    public string Pin;
    public decimal Bakiye;
}

class Gunluk
{
    private readonly List<string> islemler = new List<string>();
    private readonly List<string> hatalar = new List<string>();

    public void Islem(string m) => islemler.Add($"{DateTime.Now:HH:mm:ss} {m}");
    public void Hata(string m) => hatalar.Add($"{DateTime.Now:HH:mm:ss} {m}");

    public void GunSonu()
    {
        var dosya = $"EOD_{DateTime.Now:ddMMyyyy}.txt";
        var satirlar = new[] { "İŞLEMLER" }.Concat(islemler).Concat(new[] { "HATALI DENEMELER" }).Concat(hatalar);
        File.WriteAllLines(dosya, satirlar);
        Console.WriteLine(File.ReadAllText(dosya));
    }
}

class Atm
{
    static readonly Gunluk gunluk = new Gunluk();

    // Demo hesaplar
    static readonly List<Hesap> hesaplar = new List<Hesap>
    {
        new Hesap { Kullanici = "ayse", Pin = "1111", Bakiye = 1500 },
        new Hesap { Kullanici = "mehmet", Pin = "2222", Bakiye = 900 }
    };

    static string Oku(string mesaj)
    {
        Console.Write(mesaj);
        return (Console.ReadLine() ?? "").Trim();
    }

    static Hesap Giris()
    {
        var ad = Oku("Kullanıcı: ");
        var pin = Oku("PIN: ");
        var hesap = hesaplar.FirstOrDefault(h => h.Kullanici == ad && h.Pin == pin);
        if (hesap == null) gunluk.Hata($"Hatalı giriş denemesi: {ad}");
        return hesap;
    }

    static void Islem(Hesap h, string secim)
    {
        if (!decimal.TryParse(Oku("Tutar: "), out decimal tutar) || tutar <= 0)
        {
            Console.WriteLine("Geçersiz tutar.");
            return;
        }
        if (secim != "2" && tutar > h.Bakiye)
        {
            Console.WriteLine("Bakiye yetersiz.");
            gunluk.Hata($"{h.Kullanici}: yetersiz bakiye ({tutar})");
            return;
        }
        h.Bakiye += secim == "2" ? tutar : -tutar;
        var ad = secim == "1" ? "Para çekme" : secim == "2" ? "Para yatırma" : "Ödeme";
        gunluk.Islem($"{h.Kullanici}: {ad} {tutar}, bakiye {h.Bakiye}");
        Console.WriteLine($"Yeni bakiye: {h.Bakiye}");
    }

    static void Main()
    {
        while (true)
        {
            var secim = Oku("1-Çek 2-Yatır 3-Ödeme 4-Gün sonu 0-Çıkış: ");
            if (secim == "0" || secim == "") return;
            if (secim == "4") { gunluk.GunSonu(); continue; }
            if (secim != "1" && secim != "2" && secim != "3") continue;
            var hesap = Giris();
            if (hesap != null) Islem(hesap, secim);
            else Console.WriteLine("Kullanıcı bulunamadı.");
        }
    }
}
