Console.Write("Введите последовательность слов: ");
string text = Console.ReadLine();

string[] words = text.Split(
    ' ', StringSplitOptions.RemoveEmptyEntries);

if (words.Length == 0)
{
    Console.WriteLine("Строка пустая");
    return;
}

string lowerCamelCase = words[0].ToLower();
string pascalCase = "";
string snakeCase = "";

for (int i = 0; i < words.Length; i++)
{
    string word = words[i].ToLower();

    string capitalized = char.ToUpper(word[0])
                         + word.Substring(1);

    pascalCase += capitalized;

    if (i > 0)
        lowerCamelCase += capitalized;
}

snakeCase = string.Join("_",
    Array.ConvertAll(words, w => w.ToLower()));

Console.WriteLine("lowerCamelCase: " + lowerCamelCase);
Console.WriteLine("PascalCase: " + pascalCase);
Console.WriteLine("snake_case: " + snakeCase);
