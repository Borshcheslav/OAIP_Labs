Console.WriteLine("Введите положительное число n:");
int n = int.Parse(Console.ReadLine());

if (n <= 0)
{
    Console.WriteLine("Ошибка: число должно быть положительным");
    return;
}

int i = 1;
int count = 0;

do
{
    if (n % i == 0)
    {
        Console.Write($"{i} ");
        count++;
    }

    i++;
}
while (i <= n);

Console.WriteLine($"\nКоличество делителей: {count}");
