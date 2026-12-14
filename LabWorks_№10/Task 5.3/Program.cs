using System;
using System.IO;

Console.Write("Введите имя файла: ");
string fileName = Console.ReadLine();

if (!File.Exists(fileName))
{
    Console.WriteLine("Файл не найден");
    return;
}

Console.Write("Введите номер элемента: ");
if (!int.TryParse(Console.ReadLine(), out int k) || k <= 0)
{
    Console.WriteLine("Неверный номер элемента");
    return;
}

using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
using (BinaryReader reader = new BinaryReader(fs))
{
    if (fs.Length % 4 != 0 || k > fs.Length / 4)
    {
        Console.WriteLine("Такого элемента нет");
        return;
    }

    fs.Seek((k - 1) * 4, SeekOrigin.Begin);

    int number = reader.ReadInt32();

    Console.WriteLine("Число: " + number);
}

