Console.Write("Введите строку: ");
string text = Console.ReadLine();

Console.Write("Введите заменяемый символ: ");
char oldChar = char.Parse(Console.ReadLine());

Console.Write("Введите новый символ: ");
char newChar = char.Parse(Console.ReadLine());

string result = text.Replace(oldChar, newChar);

Console.WriteLine("Результат: " + result);
