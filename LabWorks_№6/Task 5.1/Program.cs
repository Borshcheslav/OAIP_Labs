Console.Write("Введите размер массива: ");
int n = int.Parse(Console.ReadLine());

int[] A = new int[n];

for (int i = 0; i < n; i++)
{
    A[i] = int.Parse(Console.ReadLine());
}

for (int i = 0; i < n - 1; i++)
{
    int min = i;

    for (int j = i + 1; j < n; j++)
    {
        Console.WriteLine(
            $"Позиции: {i + 1}, {j + 1}");

        if (A[j] < A[min])
            min = j;
    }

    int temp = A[i];
    A[i] = A[min];
    A[min] = temp;
}

Console.WriteLine("Отсортированный массив:");
Console.WriteLine(string.Join(", ", A));