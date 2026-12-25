using System;
using System.IO;
using ZXing;
using ZXing.Common;

// Code 128 barkodu üretir, PGM görüntüsü olarak diske yazar ve dosyadan geri okur.
class Program
{
    static void Uret(string metin, string yol)
    {
        var yazici = new BarcodeWriterPixelData
        {
            Format = BarcodeFormat.CODE_128,
            Options = new EncodingOptions { Width = 400, Height = 120, Margin = 10 }
        };
        var resim = yazici.Write(metin);
        using var dosya = File.Create(yol);
        var baslik = System.Text.Encoding.ASCII.GetBytes($"P5\n{resim.Width} {resim.Height}\n255\n");
        dosya.Write(baslik);
        for (int i = 0; i < resim.Pixels.Length; i += 4) dosya.WriteByte(resim.Pixels[i]);
    }

    static string Oku(string yol)
    {
        var veri = File.ReadAllBytes(yol);
        int satir = 0, i = 0;
        while (satir < 3) if (veri[i++] == '\n') satir++;
        var boyut = System.Text.Encoding.ASCII.GetString(veri, 0, i).Split('\n')[1].Split(' ');
        int w = int.Parse(boyut[0]), h = int.Parse(boyut[1]);
        var kaynak = new RGBLuminanceSource(veri[i..], w, h, RGBLuminanceSource.BitmapFormat.Gray8);
        var okuyucu = new BarcodeReaderGeneric();
        return okuyucu.Decode(kaynak)?.Text;
    }

    static void Main()
    {
        Console.Write("Barkoda dönüştürülecek metin: ");
        var metin = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(metin)) return;
        Console.Write("Kayıt yolu (boş: barkod.pgm): ");
        var yol = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(yol)) yol = "barkod.pgm";
        Uret(metin, yol);
        Console.WriteLine($"Kaydedildi: {Path.GetFullPath(yol)}");
        Console.WriteLine($"Okunan: {Oku(yol) ?? "okunamadı"}");
    }
}
