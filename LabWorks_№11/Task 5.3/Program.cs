using System;

class Program
{
    static double Arithmetic(int n, double first = 0, double step = 1)
    {
        return first + (n - 1) * step;
    }

    static void Main()
    {
        Console.Write("Введите номер члена прогрессии: ");
        int n = int.Parse(Console.ReadLine());

        if (n <= 0)
        {
            Console.WriteLine("Номер должен быть больше нуля");
            return;
        }

        Console.WriteLine("Результат по умолчанию: " + Arithmetic(n));

        Console.WriteLine("Результат с параметрами: " + Arithmetic(n, 2, 3));
    }
}

