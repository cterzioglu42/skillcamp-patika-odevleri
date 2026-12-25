using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class KarakterDegistirme
{
    static string Degistir(string k) =>
        k.Length < 2 ? k : k[k.Length - 1] + k.Substring(1, k.Length - 2) + k[0];

    static void Main()
    {
        Console.Write("Metin: ");
        var kelimeler = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine(string.Join(" ", kelimeler.Select(Degistir)));
    }
}
