using System;

class Program
{
    static double Average(params double[] numbers)
    {
        double sum = 0;

        foreach (double number in numbers)
        {
            sum += number;
        }

        return sum / numbers.Length;
    }

    static void Main()
    {
        Console.Write("Введите количество чисел: ");
        int n = int.Parse(Console.ReadLine());

        if (n <= 0)
        {
            Console.WriteLine("Количество чисел должно быть больше нуля");
            return;
        }

        double[] numbers = new double[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write("Введите число: ");
            numbers[i] = double.Parse(Console.ReadLine());
        }

        Console.WriteLine("Среднее арифметическое: " + Average(numbers));
    }
}

