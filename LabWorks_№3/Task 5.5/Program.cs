Console.WriteLine("Введите год:");
int y = int.Parse(Console.ReadLine());

Console.WriteLine("Введите номер месяца:");
int m = int.Parse(Console.ReadLine());

if (m < 1 || m > 12)
{
    Console.WriteLine("Некорректный месяц");
    return;
}

bool leap = (y % 4 == 0 && y % 100 != 0) || y % 400 == 0;

int days = m switch
{
    2 => leap ? 29 : 28,
    4 or 6 or 9 or 11 => 30,
    _ => 31
};

string season = m switch
{
    12 or 1 or 2 => "Зима",
    3 or 4 or 5 => "Весна",
    6 or 7 or 8 => "Лето",
    _ => "Осень"
};

Console.WriteLine(
    $"{(leap ? "Високосный" : "Невисокосный")}, {days}, {season}");
