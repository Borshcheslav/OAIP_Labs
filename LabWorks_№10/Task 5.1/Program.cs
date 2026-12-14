using System;
using System.IO;

Console.Write("Введите имя файла: ");
string fileName = Console.ReadLine();

Console.Write("Введите n: ");
if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
{
    Console.WriteLine("Неверное количество чисел");
    return;
}

Random random = new Random();

using (FileStream fs = new FileStream(fileName, FileMode.Create, FileAccess.Write))
using (BinaryWriter writer = new BinaryWriter(fs))
{
    for (int i = 0; i < n; i++)
    {
        writer.Write(random.Next(1, 101));
    }
}

Console.WriteLine("Файл успешно создан");

