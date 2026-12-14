Console.Write("Введите размер массива: ");
int n = int.Parse(Console.ReadLine());

int[] A = new int[n];

for (int i = 0; i < n; i++)
{
    A[i] = int.Parse(Console.ReadLine());
}

for (int i = 1; i < n; i++)
{
    int temp = A[i];
    int j = i - 1;

    while (j >= 0)
    {
        Console.WriteLine(
            $"Позиции: {j + 1}, {j + 2}");

        if (A[j] < temp)
            break;

        A[j + 1] = A[j];
        j--;
    }

    A[j + 1] = temp;
}

Console.WriteLine("Отсортированный массив:");
Console.WriteLine(string.Join(", ", A));
