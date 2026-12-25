using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Fibonacci
{
    public static IEnumerable<long> Uret(int derinlik)
    {
        long a = 0, b = 1;
        for (int i = 0; i < derinlik; i++)
        {
            yield return a;
            (a, b) = (b, a + b);
        }
    }
}

class FibonacciOrtalama
{
    static void Main()
    {
        Console.Write("Derinlik: ");
        if (!int.TryParse(Console.ReadLine(), out int derinlik) || derinlik <= 0 || derinlik > 90)
        {
            Console.WriteLine("1-90 arasında bir sayı giriniz.");
            return;
        }
        Console.WriteLine($"Ortalama: {Fibonacci.Uret(derinlik).Average(x => (double)x)}");
    }
}
