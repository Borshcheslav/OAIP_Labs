using System;
using System.IO;

Console.Write("Имя файла: ");
string path = Console.ReadLine();

if (File.Exists(path))
{
    Console.WriteLine("Файл найден");
}
else
{
    Console.WriteLine("Файл не найден");
}

