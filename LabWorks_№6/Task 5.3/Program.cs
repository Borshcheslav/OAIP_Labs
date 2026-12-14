Console.Write("Введите размер массива: ");
int n = int.Parse(Console.ReadLine());

int[] A = new int[n];

for (int i = 0; i < n; i++)
{
    A[i] = int.Parse(Console.ReadLine());
}

int step = n;
bool flag = false;

while (step > 1 || flag)
{
    if (step > 1)
        step = step * 4 / 5;

    flag = false;

    for (int i = 0; i + step < n; i += step)
    {
        Console.WriteLine(
            $"Позиции: {i + 1}, {i + step + 1}");

        if (A[i] > A[i + step])
        {
            int temp = A[i];
            A[i] = A[i + step];
            A[i + step] = temp;

            flag = true;
        }
    }
}

Console.WriteLine("Отсортированный массив:");
Console.WriteLine(string.Join(", ", A));