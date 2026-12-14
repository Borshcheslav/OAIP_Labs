using System;

class Program
{
    static double Area(double side)
    {
        return side * side;
    }

    static double Area(double length, double width)
    {
        return length * width;
    }

    static void Main()
    {
        Console.Write("Введите сторону квадрата: ");
        double side = double.Parse(Console.ReadLine());

        Console.Write("Введите длину прямоугольника: ");
        double length = double.Parse(Console.ReadLine());

        Console.Write("Введите ширину прямоугольника: ");
        double width = double.Parse(Console.ReadLine());

        Console.WriteLine("Площадь квадрата: " + Area(side));
        Console.WriteLine("Площадь прямоугольника: " + Area(length, width));
    }
}
