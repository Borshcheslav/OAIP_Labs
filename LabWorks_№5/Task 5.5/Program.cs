int[][] a =
{
    new int[] { 5, 2, 3 },
    new int[] { 1, 4 },
    new int[] { 7, 2, 1, 5 },
    new int[] { 3, 6, 2 }
};

int[] sums = new int[a.Length];

for (int i = 0; i < a.Length; i++)
{
    sums[i] = 0;

    foreach (int x in a[i])
        sums[i] += x;
}

for (int i = 0; i < a.Length - 1; i++)
{
    for (int j = 0; j < a.Length - i - 1; j++)
    {
        if (sums[j] < sums[j + 1])
        {
            (sums[j], sums[j + 1]) = (sums[j + 1], sums[j]);
            (a[j], a[j + 1]) = (a[j + 1], a[j]);
        }
    }
}

Console.WriteLine("Строки по убыванию суммы:");

for (int i = 0; i < a.Length; i++)
{
    Console.WriteLine(
        $"{string.Join(", ", a[i])} | Сумма: {sums[i]}");
}
