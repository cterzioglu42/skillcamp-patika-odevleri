using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

abstract class Sekil
{
    public abstract double Alan();
    public abstract double Cevre();
}

class Daire : Sekil
{
    private readonly double r;
    public Daire(double r) => this.r = r;
    public override double Alan() => Math.PI * r * r;
    public override double Cevre() => 2 * Math.PI * r;
}

class Dikdortgen : Sekil
{
    private readonly double a, b;
    public Dikdortgen(double a, double b) { this.a = a; this.b = b; }
    public override double Alan() => a * b;
    public override double Cevre() => 2 * (a + b);
}

class Ucgen : Sekil
{
    private readonly double a, b, c;
    public Ucgen(double a, double b, double c)
    {
        if (a + b <= c || a + c <= b || b + c <= a) throw new ArgumentException("Bu kenarlarla üçgen oluşmaz.");
        this.a = a; this.b = b; this.c = c;
    }
    public override double Alan()
    {
        double u = Cevre() / 2;
        return Math.Sqrt(u * (u - a) * (u - b) * (u - c));
    }
    public override double Cevre() => a + b + c;
}

class AlanHesaplama
{
    static double Oku(string mesaj)
    {
        while (true)
        {
            Console.Write(mesaj);
            if (double.TryParse(Console.ReadLine(), out double v) && v > 0) return v;
            Console.WriteLine("Pozitif bir sayı giriniz.");
        }
    }

    static Sekil SekilOlustur(string secim)
    {
        switch (secim)
        {
            case "1": return new Daire(Oku("Yarıçap: "));
            case "2": return new Ucgen(Oku("a: "), Oku("b: "), Oku("c: "));
            case "3": double k = Oku("Kenar: "); return new Dikdortgen(k, k);
            case "4": return new Dikdortgen(Oku("En: "), Oku("Boy: "));
            default: throw new ArgumentException("Geçersiz şekil.");
        }
    }

    static void Main()
    {
        Console.Write("Şekil (1-Daire 2-Üçgen 3-Kare 4-Dikdörtgen): ");
        try
        {
            var sekil = SekilOlustur(Console.ReadLine());
            Console.Write("Hesap (1-Alan 2-Çevre 3-Hacim): ");
            var hesap = Console.ReadLine();
            double sonuc = hesap == "1" ? sekil.Alan()
                : hesap == "2" ? sekil.Cevre()
                : hesap == "3" ? sekil.Alan() * Oku("Prizma yüksekliği: ")
                : throw new ArgumentException("Geçersiz hesap.");
            Console.WriteLine($"Sonuç: {sonuc:F2}");
        }
        catch (ArgumentException e)
        {
            Console.WriteLine(e.Message);
        }
    }
}
