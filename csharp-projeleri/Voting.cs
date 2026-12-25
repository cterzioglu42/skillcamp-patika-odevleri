using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class OylamaSistemi
{
    private readonly HashSet<string> kullanicilar = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "admin", "canan" };
    private readonly HashSet<string> oyVerenler = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, int> oylar = new Dictionary<string, int>
    {
        { "Film", 0 }, { "Tech Stack", 0 }, { "Spor", 0 }
    };

    public bool OyVer()
    {
        Console.Write("Kullanıcı adı (bitirmek için boş bırakın): ");
        var ad = (Console.ReadLine() ?? "").Trim();
        if (ad == "") return false;
        if (kullanicilar.Add(ad)) Console.WriteLine("Kayıt oluşturuldu.");
        if (oyVerenler.Contains(ad))
        {
            Console.WriteLine("Zaten oy verdiniz.");
            return true;
        }
        var kategoriler = oylar.Keys.ToList();
        for (int i = 0; i < kategoriler.Count; i++) Console.WriteLine($"{i + 1}-{kategoriler[i]}");
        Console.Write("Seçiminiz: ");
        if (int.TryParse(Console.ReadLine(), out int s) && s >= 1 && s <= kategoriler.Count)
        {
            oylar[kategoriler[s - 1]]++;
            oyVerenler.Add(ad);
        }
        else Console.WriteLine("Geçersiz seçim.");
        return true;
    }

    public void Sonuclar()
    {
        int toplam = oylar.Values.Sum();
        foreach (var o in oylar)
            Console.WriteLine($"{o.Key}: {o.Value} oy (%{(toplam == 0 ? 0 : 100.0 * o.Value / toplam):F1})");
    }
}

class Voting
{
    static void Main()
    {
        var sistem = new OylamaSistemi();
        while (sistem.OyVer()) { }
        sistem.Sonuclar();
    }
}
