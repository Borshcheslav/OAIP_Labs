double usdRate = 84.24;
double eurRate = 97.3;

Console.WriteLine("Сумма в рублях:");
double rubles = double.Parse(Console.ReadLine());

Console.WriteLine("Введите валюту (USD/EUR):");
string currency = Console.ReadLine().ToUpper();

double result = rubles;

if (currency == "USD")
    result = rubles / usdRate;
else if (currency == "EUR")
    result = rubles / eurRate;

Console.WriteLine($"Результат: {result:F2}");
