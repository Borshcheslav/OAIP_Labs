using System;
using System.IO;

Console.Write("Введите имя файла: ");
string fileName = Console.ReadLine();

if (!File.Exists(fileName))
{
    Console.WriteLine("Файл не найден");
    return;
}

using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
using (BinaryReader reader = new BinaryReader(fs))
{
    if (fs.Length % 4 != 0)
    {
        Console.WriteLine("Неверный формат файла");
        return;
    }

    int sum = 0;

    while (fs.Position < fs.Length)
    {
        int number = reader.ReadInt32();

        Console.WriteLine(number);
        sum += number;
    }

    Console.WriteLine("Сумма: " + sum);
}

