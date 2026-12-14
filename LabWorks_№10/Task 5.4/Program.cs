using System;
using System.IO;

Console.Write("Введите имя файла: ");
string fileName = Console.ReadLine();

if (!File.Exists(fileName))
{
    Console.WriteLine("Файл не найден");
    return;
}

Console.Write("Первое число диапазона: ");
if (!int.TryParse(Console.ReadLine(), out int first))
{
    Console.WriteLine("Неверный номер");
    return;
}

Console.Write("Последнее число диапазона: ");
if (!int.TryParse(Console.ReadLine(), out int last))
{
    Console.WriteLine("Неверный номер");
    return;
}

using (FileStream fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
using (BinaryReader reader = new BinaryReader(fs))
{
    int count = (int)(fs.Length / 4);

    if (fs.Length % 4 != 0 || first < 1 || last < first || last > count)
    {
        Console.WriteLine("Неверный диапазон");
        return;
    }

    fs.Seek((first - 1) * 4, SeekOrigin.Begin);

    int sum = 0;

    for (int i = first; i <= last; i++)
    {
        int number = reader.ReadInt32();
        sum += number;
    }

    Console.WriteLine("Сумма: " + sum);
}
