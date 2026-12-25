using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class SessizHarf
{
    static bool SessizMi(char c) => char.IsLetter(c) && "aeıioöuüAEIİOÖUÜ".IndexOf(c) < 0;

    static bool YanYana(string kelime) =>
        kelime.Zip(kelime.Skip(1), (a, b) => SessizMi(a) && SessizMi(b)).Any(x => x);

    static void Main()
    {
        Console.Write("Metin: ");
        var kelimeler = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine(string.Join(" ", kelimeler.Select(k => YanYana(k).ToString())));
    }
}
