using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class TersKaydirma
{
    // Her karakter bir önceki konuma kayar, ilk karakter sona gider: Merhaba -> erhabaM
    static string Kaydir(string kelime) => kelime.Length < 2 ? kelime : kelime.Substring(1) + kelime[0];

    static void Main()
    {
        Console.Write("Metin: ");
        var kelimeler = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine(string.Join(" ", kelimeler.Select(Kaydir)));
    }
}
