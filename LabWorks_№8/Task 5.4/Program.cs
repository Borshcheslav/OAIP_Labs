Console.Write("Введите текст: ");
string text = Console.ReadLine();

string[] sentences = text.Split(
    new char[] { '.', '?', '!' },
    StringSplitOptions.RemoveEmptyEntries);

foreach (string sentence in sentences)
{
    string result = sentence.Trim();

    if (result != "")
        Console.WriteLine(result);
}
