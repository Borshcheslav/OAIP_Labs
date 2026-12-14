Console.WriteLine("Введите значение радиуса: ");
double r = double.Parse(Console.ReadLine());

double s = 4 * Math.PI * r * r;

Console.WriteLine($"{s:F3}");
