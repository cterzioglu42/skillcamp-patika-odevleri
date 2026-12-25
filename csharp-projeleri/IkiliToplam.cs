using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class IkiliToplam
{
    static int Hesapla(int a, int b) => a == b ? (a + b) * (a + b) : a + b;

    static void Main()
    {
        Console.Write("Sayı ikilileri: ");
        var s = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        var sonuc = Enumerable.Range(0, s.Length / 2).Select(i => Hesapla(s[2 * i], s[2 * i + 1]));
        Console.WriteLine(string.Join(" ", sonuc));
    }
}
