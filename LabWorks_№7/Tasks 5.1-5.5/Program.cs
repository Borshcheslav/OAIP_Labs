using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
            Console.WriteLine("1. Работа со списками");
            Console.WriteLine("2. Поиск элемента");
            Console.WriteLine("3. Подсчёт символов");
            Console.WriteLine("4. Расчёт покупки");
            Console.WriteLine("5. Множества студентов");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите задание: ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 3: Task3(); break;
                case 4: Task4(); break;
                case 5: Task5(); break;
                case 0: return;
                default:
                    Console.WriteLine("Неверный пункт меню");
                    break;
            }
        }
    }

    // 5.1. Работа со списками
    static void Task1()
    {
        List<string> products = new()
        {
            "Яблоко",
            "Печенье",
            "Шоколад"
        };

        while (true)
        {
            Console.WriteLine("\n1. Вывести список");
            Console.WriteLine("2. Добавить продукт");
            Console.WriteLine("3. Удалить продукт по индексу");
            Console.WriteLine("0. Назад");
            Console.Write("Выберите действие: ");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                for (int i = 0; i < products.Count; i++)
                    Console.WriteLine($"{i}. {products[i]}");
            }
            else if (choice == 2)
            {
                Console.Write("Введите продукт: ");
                products.Add(Console.ReadLine());
            }
            else if (choice == 3)
            {
                Console.Write("Введите индекс: ");
                int index = int.Parse(Console.ReadLine());

                if (index >= 0 && index < products.Count)
                    products.RemoveAt(index);
                else
                    Console.WriteLine("Неверный индекс");
            }
            else if (choice == 0)
                break;
            else
                Console.WriteLine("Неверная команда");
        }
    }

    // 5.2. Методы списков
    static void Task2()
    {
        List<int> numbers = new()
        {
            67, 69, 333, 666, 777
        };

        Console.Write("Введите число: ");
        int number = int.Parse(Console.ReadLine());

        if (numbers.Contains(number))
        {
            int index = numbers.IndexOf(number);
            Console.WriteLine("Число есть в списке");
            Console.WriteLine($"Первая позиция: {index + 1}");
        }
        else
            Console.WriteLine("Числа нет в списке");
    }

    // 5.3. Подсчёт символов
    static void Task3()
    {
        Dictionary<char, int> symbols = new();

        Console.Write("Введите текст: ");
        string text = Console.ReadLine();

        foreach (char symbol in text)
        {
            if (symbols.ContainsKey(symbol))
                symbols[symbol]++;
            else
                symbols.Add(symbol, 1);
        }

        foreach (var element in symbols)
        {
            string name = element.Key == ' '
                ? "[пробел]"
                : element.Key.ToString();

            Console.WriteLine($"{name} = {element.Value}");
        }
    }

    // 5.4. Расчёт стоимости покупки
    static void Task4()
    {
        Dictionary<string, decimal> prices = new()
        {
            { "Яблоко", 100m },
            { "Молоко", 120m },
            { "Хлеб", 60m },
            { "Шоколад", 150m }
        };

        Console.WriteLine("Список товаров:");

        foreach (var item in prices)
            Console.WriteLine($"{item.Key} — {item.Value} руб.");

        Console.Write("Введите название продукта: ");
        string product = Console.ReadLine();

        if (prices.TryGetValue(product, out decimal price))
        {
            Console.Write("Введите количество: ");
            int quantity = int.Parse(Console.ReadLine());

            if (quantity > 0)
                Console.WriteLine($"Итого: {price * quantity} руб.");
            else
                Console.WriteLine("Количество должно быть больше 0");
        }
        else
            Console.WriteLine("Такого продукта нет в списке");
    }

    // 5.5. Обработка множеств
    static void Task5()
    {
        HashSet<string> teacher1 = new()
        {
            "Иванов Иван",
            "Петров Пётр",
            "Сидоров Алексей",
            "Смирнова Анна"
        };

        HashSet<string> teacher2 = new()
        {
            "Петров Пётр",
            "Смирнова Анна",
            "Кузнецов Олег",
            "Волкова Мария"
        };

        // Все студенты на пересдаче
        HashSet<string> all = new(teacher1);
        all.UnionWith(teacher2);

        // Не сдали оба зачёта
        HashSet<string> both = new(teacher1);
        both.IntersectWith(teacher2);

        // Не сдали только один зачёт
        HashSet<string> onlyOne = new(teacher1);
        onlyOne.SymmetricExceptWith(teacher2);

        Console.WriteLine($"\nВсего на пересдаче: {all.Count}");
        foreach (string student in all)
            Console.WriteLine(student);

        Console.WriteLine($"\nНе сдали оба зачёта: {both.Count}");
        foreach (string student in both)
            Console.WriteLine(student);

        Console.WriteLine($"\nНе сдали только один зачёт: {onlyOne.Count}");
        foreach (string student in onlyOne)
            Console.WriteLine(student);
    }
}

