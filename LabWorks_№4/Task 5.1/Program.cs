Console.WriteLine("Введите число n:");
int n = int.Parse(Console.ReadLine());

if (n < 1)
{
    Console.WriteLine("Ошибка: число должно быть больше 0");
    return;
}

for (int i = 1; i <= n; i++)
{
    for (int j = 1; j <= n; j++)
    {
        Console.Write($"{i * j,4}");
    }
    Console.WriteLine();
}
