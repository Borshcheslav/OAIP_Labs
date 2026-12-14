using System;
using System.IO;

Console.Write("Имя файла: ");
string path = Console.ReadLine();

if (File.Exists(path))
{
    Console.WriteLine("Текущее содержимое файла:");

    using (StreamReader reader = new StreamReader(path))
    {
        string line;

        while ((line = reader.ReadLine()) != null)
        {
            Console.WriteLine(line);
        }
    }

    Console.WriteLine("Строки для добавления (для выхода введите /end):");

    using (StreamWriter writer = new StreamWriter(path, true))
    {
        while (true)
        {
            string input = Console.ReadLine();

            if (input == "/end")
            {
                break;
            }

            writer.WriteLine(input);
        }
    }

    Console.WriteLine("Запись завершена");
}
else
{
    Console.WriteLine("Файл не найден");
}

