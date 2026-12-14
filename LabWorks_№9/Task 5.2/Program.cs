using System;
using System.IO;

Console.Write("Имя файла: ");
string path = Console.ReadLine();

if (File.Exists(path))
{
    Console.WriteLine("Файл найден");
    Console.WriteLine("Содержимое:");

    foreach (string line in File.ReadLines(path))
    {
        Console.WriteLine(line);
    }
}
else
{
    Console.WriteLine("Файл не найден");
}

