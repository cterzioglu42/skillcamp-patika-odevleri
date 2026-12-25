using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Daire
{
    private readonly int r;
    public Daire(int r) => this.r = r;

    private bool Cevrede(int x, int y) => Math.Abs(Math.Sqrt(x * x + y * y) - r) < 0.5;

    public void Ciz()
    {
        for (int y = -r; y <= r; y++)
        {
            for (int x = -r; x <= r; x++)
                Console.Write(Cevrede(x, y) ? "* " : "  ");
            Console.WriteLine();
        }
    }
}

class DaireCizme
{
    static void Main()
    {
        Console.Write("Yarıçap: ");
        if (int.TryParse(Console.ReadLine(), out int r) && r > 0)
            new Daire(r).Ciz();
        else
            Console.WriteLine("Pozitif bir sayı giriniz.");
    }
}
