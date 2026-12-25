using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Ucgen
{
    private readonly int boyut;
    public Ucgen(int boyut) => this.boyut = boyut;

    private string Satir(int i) => new string(' ', boyut - i) + new string('*', 2 * i - 1);

    public void Ciz()
    {
        for (int i = 1; i <= boyut; i++)
            Console.WriteLine(Satir(i));
    }
}

class UcgenCizme
{
    static void Main()
    {
        Console.Write("Boyut: ");
        if (int.TryParse(Console.ReadLine(), out int boyut) && boyut > 0)
            new Ucgen(boyut).Ciz();
        else
            Console.WriteLine("Pozitif bir sayı giriniz.");
    }
}
