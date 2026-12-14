// Task 5.1
Console.Write("Введите длину массива: ");
int n = int.Parse(Console.ReadLine());

if (n <= 0)
{
    Console.WriteLine("Некорректная длина массива");
    return;
}

int[] a = new int[n];

Console.WriteLine("1 - ввод вручную, 2 - случайные числа");
int choice = int.Parse(Console.ReadLine());

for (int i = 0; i < n; i++)
{
    if (choice == 1)
    {
        Console.Write($"Введите элемент [{i}]: ");
        a[i] = int.Parse(Console.ReadLine());
    }
    else
    {
        a[i] = Random.Shared.Next(1, 100);
    }
}

Console.WriteLine("Массив: " + string.Join(", ", a));

// Task 5.2
Console.Write("Введите число для поиска: ");
int number = int.Parse(Console.ReadLine());

bool found = false;

for (int i = 0; i < n; i++)
{
    if (a[i] == number)
    {
        Console.WriteLine($"Позиция элемента: {i + 1}");
        found = true;
    }
}

if (!found)
{

    Console.WriteLine("Элемент не найден");
}

// Task 5.3
int min = a[0];
int max = a[0];

for (int i = 1; i < n; i++)
{
    if (a[i] < min)
        min = a[i];

    if (a[i] > max)
        max = a[i];
}

Console.WriteLine($"Минимальный элемент: {min}");
Console.WriteLine($"Максимальный элемент: {max}");
