Console.WriteLine("Введите три стороны треугольника:");

double a = double.Parse(Console.ReadLine());
double b = double.Parse(Console.ReadLine());
double c = double.Parse(Console.ReadLine());

if (a > 0 && b > 0 && c > 0 &&
    a + b > c && a + c > b && b + c > a)
{
    Console.Write("Треугольник существует, ");

    if (a == b && b == c)
        Console.WriteLine("равносторонний");
    else if (a == b || a == c || b == c)
        Console.WriteLine("равнобедренный");
    else
        Console.WriteLine("разносторонний");
}
else
{
    Console.WriteLine("Треугольник не существует");
}
