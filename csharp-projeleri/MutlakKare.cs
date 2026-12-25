using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class MutlakKare
{
    const int Sinir = 67;

    static void Main()
    {
        Console.Write("Sayılar: ");
        var s = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToList();
        int kucukler = s.Where(x => x < Sinir).Sum(x => Sinir - x);
        int buyukler = s.Where(x => x > Sinir).Sum(x => (x - Sinir) * (x - Sinir));
        Console.WriteLine($"{kucukler} {buyukler}");
    }
}
