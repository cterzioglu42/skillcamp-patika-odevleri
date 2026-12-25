using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class KarakterCikarma
{
    static string Cikar(string metin, int index) =>
        index >= 0 && index < metin.Length ? metin.Remove(index, 1) : metin;

    static void Main()
    {
        Console.Write("Girdi (ör. Algoritma,3 Algoritma,0): ");
        var parcalar = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var sonuclar = parcalar.Select(p => p.Split(','))
            .Where(p => p.Length == 2 && int.TryParse(p[1], out _))
            .Select(p => Cikar(p[0], int.Parse(p[1])));
        Console.WriteLine(string.Join(" ", sonuclar));
    }
}
