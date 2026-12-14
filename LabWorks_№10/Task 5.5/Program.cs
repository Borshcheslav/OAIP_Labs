using System;
using System.IO;
using System.Text;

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

Console.Write("Введите новое значение: ");
if (!int.TryParse(Console.ReadLine(), out int newValue))
{
    Console.WriteLine("Неверное значение");
    return;
}

using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite))
using (BinaryReader reader = new BinaryReader(fs, Encoding.UTF8, true))
using (BinaryWriter writer = new BinaryWriter(fs, Encoding.UTF8, true))
{
    int count = (int)(fs.Length / 4);

    if (fs.Length % 4 != 0 || k > count)
    {
        Console.WriteLine("Неверный формат или номер элемента");
        return;
    }

    fs.Seek((k - 1) * 4, SeekOrigin.Begin);

    int oldValue = reader.ReadInt32();

    Console.WriteLine("Старое значение: " + oldValue);

    fs.Seek((k - 1) * 4, SeekOrigin.Begin);

    writer.Write(newValue);
    writer.Flush();

    Console.WriteLine("Новый файл:");

    fs.Seek(0, SeekOrigin.Begin);

    while (fs.Position < fs.Length)
    {
        Console.WriteLine(reader.ReadInt32());
    }
}

