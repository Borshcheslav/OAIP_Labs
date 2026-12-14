Console.Write("Введите строку: ");
string text = Console.ReadLine();

Console.WriteLine("1 - Верхний регистр");
Console.WriteLine("2 - Нижний регистр");

int choice = int.Parse(Console.ReadLine());

if (choice == 1)
    Console.WriteLine(text.ToUpper());
else if (choice == 2)
    Console.WriteLine(text.ToLower());
else
    Console.WriteLine("Неверный выбор");