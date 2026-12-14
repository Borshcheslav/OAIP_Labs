Console.WriteLine("Сумма: ");
double x = double.Parse(Console.ReadLine());

Console.WriteLine("Годовая ставка: ");
double s = double.Parse(Console.ReadLine());

Console.WriteLine("Срок: ");
int n = int.Parse(Console.ReadLine());

double S = x * Math.Pow(1 + s / 100, n);

Console.WriteLine($"Сумма на вкладе: {S:F1} руб.");
