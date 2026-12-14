Console.WriteLine("Введите число n:");
int n = int.Parse(Console.ReadLine());

if (n < 0)
{
    Console.WriteLine("Факториал не существует");
    return;
}

if (n > 20)
{
    Console.WriteLine("Слишком большое число");
    return;
}

long factorial = 1;
int i = 1;

while (i <= n)
{
    factorial *= i;
    i++;
}

Console.WriteLine($"Факториал числа {n} = {factorial}");
