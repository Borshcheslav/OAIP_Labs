Console.WriteLine("Введите x:");
double x = double.Parse(Console.ReadLine());

Console.WriteLine("Введите a:");
double a = double.Parse(Console.ReadLine());

double y;

if (x < 0)
{
    y = a + Math.Pow(x, 3);
}
else if (x < 3)
{
    y = Math.Sin(x) + Math.Cos(a);
}
else if (x < 5)
{
    if (a == x)
    {
        Console.WriteLine("Результат вычислить невозможно");
        return;
    }

    y = 1.0 / (a - x);
}
else
{
    if (x - a < 0)
    {
        Console.WriteLine("Результат вычислить невозможно");
        return;
    }

    y = Math.Sqrt(x - a);
}

Console.WriteLine($"Результат: {y:F2}");
