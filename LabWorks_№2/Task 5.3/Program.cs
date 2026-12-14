Console.WriteLine("Введите количество секунд: ");
int n = int.Parse(Console.ReadLine());

n = n % 86400;

int hours = n / 3600;
int minutes = n % 3600 / 60;
int seconds = n % 60;

Console.WriteLine($"{hours:D2}:{minutes:D2}:{seconds:D2}");
