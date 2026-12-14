using System;
using System.IO;

Console.Write("Имя файла: ");
string path = Console.ReadLine();

if (File.Exists(path))
{
    Console.Write("Введите символ для поиска: ");
    string input = Console.ReadLine();

    if (input.Length > 0)
    {
        char symbol = input[0];
        int count = 0;

        using (StreamReader reader = new StreamReader(path))
        {
            int value;

            while ((value = reader.Read()) != -1)
            {
                if ((char)value == symbol)
                {
                    count++;
                }
            }
        }

        Console.WriteLine("Количество вхождений: " + count);
    }
    else
    {
        Console.WriteLine("Символ не введён");
    }
}
else
{
    Console.WriteLine("Файл не найден");
}
