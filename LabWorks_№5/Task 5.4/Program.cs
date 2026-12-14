Console.Write("Введите количество строк n: ");
int n = int.Parse(Console.ReadLine());

Console.Write("Введите количество столбцов m: ");
int m = int.Parse(Console.ReadLine());

if (n <= 0 || m <= 0)
{
    Console.WriteLine("Некорректная размерность");
    return;
}

int[,] a = new int[n, m];

for (int i = 0; i < n; i++)
{
    for (int j = 0; j < m; j++)
    {
        a[i, j] = Random.Shared.Next(1, 100);
        Console.Write($"{a[i, j],4}");
    }
    Console.WriteLine();
}

Console.Write("Введите номер строки: ");
int row = int.Parse(Console.ReadLine());

if (row < 1 || row > n)
{
    Console.WriteLine("Некорректный номер строки");
    return;
}

int sum = 0;

for (int j = 0; j < m; j++)
    sum += a[row - 1, j];

Console.WriteLine($"Сумма элементов строки: {sum}");