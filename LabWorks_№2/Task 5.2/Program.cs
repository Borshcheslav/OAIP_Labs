Console.WriteLine("Имя: ");
string name = Console.ReadLine();

Console.WriteLine("Рост: ");
int hCm = int.Parse(Console.ReadLine());

Console.WriteLine("Масса тела в кг: ");
double m = double.Parse(Console.ReadLine());

double h = hCm / 100.0;
double imt = m / (h * h);

Console.WriteLine($"{name}, ваш ИМТ={imt:F2}");