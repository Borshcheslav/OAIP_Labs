Console.Write("Введите строку: ");
string text = Console.ReadLine();

char[] chars = text.ToCharArray();

Array.Reverse(chars);

Console.WriteLine("Результат: " + new string(chars));
