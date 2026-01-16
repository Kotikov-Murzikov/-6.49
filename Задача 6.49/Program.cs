
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());

        int m = 0;
        while (n > 0)
        {
            m += n % 10;
            n /= 10;
        }
        Console.WriteLine($"{m > 10}");
    }
}