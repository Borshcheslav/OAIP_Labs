using System;
using System.IO;

Console.Write("Имя первого файла: ");
string sourceFile = Console.ReadLine();

Console.Write("Имя второго файла: ");
string secondFile = Console.ReadLine();

if (File.Exists(sourceFile))
{
    string content = File.ReadAllText(sourceFile);

    File.WriteAllText(secondFile, content);

    Console.WriteLine("Данные скопированы");
}
else
{
    Console.WriteLine("Первый файл не найден");
}

